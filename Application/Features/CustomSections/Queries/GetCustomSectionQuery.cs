using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.CustomSections.Queries;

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
