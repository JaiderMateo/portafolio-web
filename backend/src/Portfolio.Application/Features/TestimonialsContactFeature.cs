using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Application.Features;

public record ListTestimonialsQuery : IRequest<IReadOnlyList<TestimonialDto>>;

public class ListTestimonialsHandler(IApplicationDbContext db) : IRequestHandler<ListTestimonialsQuery, IReadOnlyList<TestimonialDto>>
{
    public async Task<IReadOnlyList<TestimonialDto>> Handle(ListTestimonialsQuery request, CancellationToken cancellationToken)
    {
        var list = await db.Testimonials.AsNoTracking()
            .Where(t => t.Visible)
            .OrderBy(t => t.OrderIndex)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        return list.Select(t => new TestimonialDto(t.Id, t.Name, t.Role, t.Company, t.AvatarUrl, t.Content, t.Rating, t.OrderIndex)).ToList();
    }
}

public record CreateContactCommand(string Name, string Email, string Subject, string Message, string? Honeypot, string ClientKey)
    : IRequest<bool>;

public class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
{
    public CreateContactCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(10000);
    }
}

public class CreateContactHandler(
    IApplicationDbContext db,
    IContactNotificationQueue queue,
    IRateLimitService rateLimit) : IRequestHandler<CreateContactCommand, bool>
{
    public async Task<bool> Handle(CreateContactCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Honeypot))
            return true;

        var ok = await rateLimit.TryConsumeAsync("contact:" + request.ClientKey, 5, TimeSpan.FromHours(1), cancellationToken).ConfigureAwait(false);
        if (!ok) return false;

        var msg = new ContactMessage
        {
            Name = request.Name,
            Email = request.Email,
            Subject = request.Subject,
            Message = request.Message,
            Read = false,
            CreatedAt = DateTime.UtcNow
        };
        db.ContactMessages.Add(msg);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        queue.Enqueue(request.Name, request.Email, request.Subject, request.Message);
        return true;
    }
}
