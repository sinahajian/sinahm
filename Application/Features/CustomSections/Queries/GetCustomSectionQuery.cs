using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Queries;

/// <summary>Visible custom sections. Set <paramref name="DockOnly"/> for the dock / navigation.</summary>
public sealed record GetCustomSectionQuery(string LangCode, bool DockOnly = false) : IQuery<IReadOnlyList<CustomSectionDto>>;

internal sealed class GetCustomSectionQueryHandler(ICustomSectionRepository sections)
    : IQueryHandler<GetCustomSectionQuery, IReadOnlyList<CustomSectionDto>>
{
    public async Task<IReadOnlyList<CustomSectionDto>> HandleAsync(GetCustomSectionQuery query, CancellationToken cancellationToken = default)
    {
        var result = query.DockOnly
            ? await sections.GetDockSectionsAsync(query.LangCode, cancellationToken)
            : await sections.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);

        return result.Select(s => s.ToCustomSectionDto(query.LangCode)).ToList();
    }
}
