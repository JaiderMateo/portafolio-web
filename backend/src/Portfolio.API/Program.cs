using System.Text;
using Hangfire;
using Hangfire.Dashboard;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Portfolio.API;
using Portfolio.Application;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Application.Features;
using Portfolio.Infrastructure;
using Portfolio.Infrastructure.Auth;
using Portfolio.Infrastructure.Persistence;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((ctx, lc) => lc
        .ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console());

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
    var jwtSecret = jwtSection["Secret"] ?? throw new InvalidOperationException("Jwt:Secret required");
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(o =>
        {
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSection["Issuer"],
                ValidAudience = jwtSection["Audience"],
                IssuerSigningKey = signingKey
            };
        });
    builder.Services.AddAuthorization();

    var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:5173", "http://localhost:3000"];
    builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
        p.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<ValidationExceptionHandler>();

    builder.Services.AddOpenApi();

    var cs = builder.Configuration.GetConnectionString("DefaultConnection");
    var hc = builder.Services.AddHealthChecks();
    if (!string.IsNullOrEmpty(cs))
        hc.AddNpgSql(cs, name: "postgres");
    var redis = builder.Configuration["Redis:ConnectionString"];
    if (!string.IsNullOrEmpty(redis))
        hc.AddRedis(redis, name: "redis");

    var app = builder.Build();

    if (args.Contains("--seed-admin"))
    {
        await using var scope = app.Services.CreateAsyncScope();
        await AdminSeed.RunAsync(scope.ServiceProvider, app.Configuration);
        Log.Information("Seed completed.");
        return;
    }

    await using (var scope = app.Services.CreateAsyncScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    app.UseSerilogRequestLogging();
    app.UseExceptionHandler();
    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(o => { o.WithTitle("Portfolio API"); });
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = [new HangfireAllowAllAuthorizationFilter()]
        });
    }

    var api = app.MapGroup("/api/v1").WithOpenApi();

    api.MapGet("/health", async (HealthCheckService health) =>
    {
        var r = await health.CheckHealthAsync().ConfigureAwait(false);
        var dict = r.Entries.ToDictionary(e => e.Key, e => e.Value.Status.ToString());
        return Results.Ok(new { status = r.Status.ToString(), checks = dict });
    }).WithName("Health");

    api.MapGet("/settings", async (IMediator m) => Results.Ok(await m.Send(new GetPublicSettingsQuery()).ConfigureAwait(false)));

    api.MapGet("/projects", async (IMediator m, bool? featured, string? tech) =>
        Results.Ok(await m.Send(new ListProjectsQuery(featured, tech)).ConfigureAwait(false)));

    api.MapGet("/projects/{slug}", async (IMediator m, string slug) =>
    {
        var p = await m.Send(new GetProjectBySlugQuery(slug)).ConfigureAwait(false);
        return p is null ? Results.NotFound() : Results.Ok(p);
    });

    api.MapGet("/skills", async (IMediator m, string? category) =>
        Results.Ok(await m.Send(new ListSkillsQuery(category)).ConfigureAwait(false)));

    api.MapGet("/experiences", async (IMediator m) =>
        Results.Ok(await m.Send(new ListExperiencesQuery()).ConfigureAwait(false)));

    api.MapGet("/blog", async (IMediator m, int page, int limit, string? tag) =>
    {
        var (items, total) = await m.Send(new ListBlogPostsQuery(page == 0 ? 1 : page, limit == 0 ? 10 : limit, tag)).ConfigureAwait(false);
        return Results.Ok(new { items, total });
    });

    api.MapGet("/blog/tags", async (IMediator m) => Results.Ok(await m.Send(new ListBlogTagsQuery()).ConfigureAwait(false)));

    api.MapGet("/blog/{slug}", async (IMediator m, string slug) =>
    {
        var p = await m.Send(new GetBlogPostBySlugQuery(slug)).ConfigureAwait(false);
        return p is null ? Results.NotFound() : Results.Ok(p);
    });

    api.MapGet("/testimonials", async (IMediator m) =>
        Results.Ok(await m.Send(new ListTestimonialsQuery()).ConfigureAwait(false)));

    api.MapPost("/contact", async (HttpContext http, IMediator m, CreateContactDto body) =>
    {
        var ip = http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var ok = await m.Send(new CreateContactCommand(body.Name, body.Email, body.Subject, body.Message, body.Honeypot, ip)).ConfigureAwait(false);
        return ok ? Results.Ok(new { success = true }) : Results.StatusCode(429);
    });

    api.MapPost("/auth/login", async (HttpContext http, IMediator m, LoginRequestDto body, IRefreshTokenService refresh) =>
    {
        var ip = http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await m.Send(new LoginCommand(body.Email, body.Password, ip)).ConfigureAwait(false);
        if (result is null)
            return Results.Json(new { error = "Invalid credentials" }, statusCode: StatusCodes.Status401Unauthorized);

        var refreshToken = await refresh.IssueAsync(result.UserId).ConfigureAwait(false);
        http.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = app.Environment.IsProduction(),
            SameSite = SameSiteMode.Strict,
            MaxAge = TimeSpan.FromDays(7),
            Path = "/api/v1/auth"
        });

        return Results.Ok(new { accessToken = result.AccessToken });
    });

    api.MapPost("/auth/refresh", async (HttpContext http, IMediator m) =>
    {
        if (!http.Request.Cookies.TryGetValue("refreshToken", out var rt) || string.IsNullOrEmpty(rt))
            return Results.Unauthorized();
        var result = await m.Send(new RefreshAccessCommand(rt)).ConfigureAwait(false);
        return result is null ? Results.Unauthorized() : Results.Ok(new { accessToken = result.AccessToken });
    });

    var admin = api.MapGroup("/admin").RequireAuthorization();

    admin.MapGet("/dashboard", async (IMediator m) => Results.Ok(await m.Send(new AdminDashboardQuery()).ConfigureAwait(false)));

    admin.MapGet("/projects", async (IMediator m) => Results.Ok(await m.Send(new AdminListProjectsQuery()).ConfigureAwait(false)));
    admin.MapPost("/projects", async (IMediator m, AdminSaveProjectBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(null)).ConfigureAwait(false) }));
    admin.MapPut("/projects/{id:int}", async (IMediator m, int id, AdminSaveProjectBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(id)).ConfigureAwait(false) }));
    admin.MapDelete("/projects/{id:int}", async (IMediator m, int id) =>
    {
        await m.Send(new AdminDeleteProjectCommand(id)).ConfigureAwait(false);
        return Results.NoContent();
    });

    admin.MapGet("/blog", async (IMediator m) => Results.Ok(await m.Send(new AdminListBlogQuery()).ConfigureAwait(false)));
    admin.MapGet("/blog/{id:int}", async (IMediator m, int id) =>
    {
        var p = await m.Send(new AdminGetBlogQuery(id)).ConfigureAwait(false);
        return p is null ? Results.NotFound() : Results.Ok(p);
    });
    admin.MapPost("/blog", async (IMediator m, AdminSaveBlogBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(null)).ConfigureAwait(false) }));
    admin.MapPut("/blog/{id:int}", async (IMediator m, int id, AdminSaveBlogBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(id)).ConfigureAwait(false) }));
    admin.MapDelete("/blog/{id:int}", async (IMediator m, int id) =>
    {
        await m.Send(new AdminDeleteBlogCommand(id)).ConfigureAwait(false);
        return Results.NoContent();
    });

    admin.MapGet("/skills", async (IMediator m) => Results.Ok(await m.Send(new AdminListSkillsQuery()).ConfigureAwait(false)));
    admin.MapPost("/skills", async (IMediator m, AdminSaveSkillBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(null)).ConfigureAwait(false) }));
    admin.MapPut("/skills/{id:int}", async (IMediator m, int id, AdminSaveSkillBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(id)).ConfigureAwait(false) }));
    admin.MapDelete("/skills/{id:int}", async (IMediator m, int id) =>
    {
        await m.Send(new AdminDeleteSkillCommand(id)).ConfigureAwait(false);
        return Results.NoContent();
    });

    admin.MapGet("/experiences", async (IMediator m) => Results.Ok(await m.Send(new AdminListExperiencesQuery()).ConfigureAwait(false)));
    admin.MapPost("/experiences", async (IMediator m, AdminSaveExperienceBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(null)).ConfigureAwait(false) }));
    admin.MapPut("/experiences/{id:int}", async (IMediator m, int id, AdminSaveExperienceBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(id)).ConfigureAwait(false) }));
    admin.MapDelete("/experiences/{id:int}", async (IMediator m, int id) =>
    {
        await m.Send(new AdminDeleteExperienceCommand(id)).ConfigureAwait(false);
        return Results.NoContent();
    });

    admin.MapGet("/testimonials", async (IMediator m) => Results.Ok(await m.Send(new AdminListTestimonialsQuery()).ConfigureAwait(false)));
    admin.MapPost("/testimonials", async (IMediator m, AdminSaveTestimonialBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(null)).ConfigureAwait(false) }));
    admin.MapPut("/testimonials/{id:int}", async (IMediator m, int id, AdminSaveTestimonialBody body) =>
        Results.Ok(new { id = await m.Send(body.ToCommand(id)).ConfigureAwait(false) }));
    admin.MapDelete("/testimonials/{id:int}", async (IMediator m, int id) =>
    {
        await m.Send(new AdminDeleteTestimonialCommand(id)).ConfigureAwait(false);
        return Results.NoContent();
    });

    admin.MapGet("/messages", async (IMediator m) => Results.Ok(await m.Send(new AdminListMessagesQuery()).ConfigureAwait(false)));
    admin.MapPatch("/messages/{id:int}", async (IMediator m, int id, PatchMessageBody body) =>
    {
        await m.Send(new AdminPatchMessageCommand(id, body.Read)).ConfigureAwait(false);
        return Results.NoContent();
    });

    admin.MapGet("/settings", async (IMediator m) => Results.Ok(await m.Send(new AdminGetSettingsQuery()).ConfigureAwait(false)));
    admin.MapPut("/settings", async (IMediator m, PutSettingBody body) =>
    {
        await m.Send(new AdminPutSettingCommand(body.Key, body.Value)).ConfigureAwait(false);
        return Results.NoContent();
    });

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

namespace Portfolio.API
{
    internal sealed record CreateContactDto(string Name, string Email, string Subject, string Message, string? Honeypot);

    internal sealed record AdminSaveProjectBody(
        string Title, string Slug, string Description, string LongDescription, List<string> TechStack,
        string? GitHubUrl, string? DemoUrl, string? ImageUrl, bool Featured, int OrderIndex)
    {
        public AdminSaveProjectCommand ToCommand(int? id) =>
            new(id, Title, Slug, Description, LongDescription, TechStack, GitHubUrl, DemoUrl, ImageUrl, Featured, OrderIndex);
    }

    internal sealed record AdminSaveBlogBody(
        string Title, string Slug, string Excerpt, string Content, List<string> Tags,
        string? CoverImageUrl, bool Published, DateTime? PublishedAt, int ReadingTimeMin)
    {
        public AdminSaveBlogCommand ToCommand(int? id) =>
            new(id, Title, Slug, Excerpt, Content, Tags, CoverImageUrl, Published, PublishedAt, ReadingTimeMin);
    }

    internal sealed record AdminSaveSkillBody(string Name, string Category, string IconName, int Proficiency, int OrderIndex)
    {
        public AdminSaveSkillCommand ToCommand(int? id) => new(id, Name, Category, IconName, Proficiency, OrderIndex);
    }

    internal sealed record AdminSaveExperienceBody(
        string Company, string Role, string Description, DateOnly StartDate, DateOnly? EndDate, bool Current, List<string> TechStack, int OrderIndex)
    {
        public AdminSaveExperienceCommand ToCommand(int? id) =>
            new(id, Company, Role, Description, StartDate, EndDate, Current, TechStack, OrderIndex);
    }

    internal sealed record AdminSaveTestimonialBody(
        string Name, string Role, string Company, string? AvatarUrl, string Content, int Rating, int OrderIndex, bool Visible)
    {
        public AdminSaveTestimonialCommand ToCommand(int? id) =>
            new(id, Name, Role, Company, AvatarUrl, Content, Rating, OrderIndex, Visible);
    }

    internal sealed record PatchMessageBody(bool Read);

    internal sealed record PutSettingBody(string Key, System.Text.Json.JsonElement Value);

    internal sealed class HangfireAllowAllAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context) => true;
    }
}
