using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Portfolio.Application.Common.Interfaces;

namespace Portfolio.Application.Features;

public record GetPublicSettingsQuery : IRequest<Dictionary<string, JsonElement>>;

public class GetPublicSettingsHandler(IApplicationDbContext db) : IRequestHandler<GetPublicSettingsQuery, Dictionary<string, JsonElement>>
{
    public async Task<Dictionary<string, JsonElement>> Handle(GetPublicSettingsQuery request, CancellationToken cancellationToken)
    {
        var rows = await db.SiteSettings.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        var dict = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            try
            {
                using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(row.ValueJson) ? "{}" : row.ValueJson);
                dict[row.Key] = doc.RootElement.Clone();
            }
            catch
            {
                /* skip invalid */
            }
        }

        return dict;
    }
}
