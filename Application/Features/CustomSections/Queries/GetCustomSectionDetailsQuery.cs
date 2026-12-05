using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.CustomSections;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.CustomSections.Queries;

/// <summary>One visible custom section with its visible items. Null if not found or hidden.</summary>
public sealed record GetCustomSectionDetailsQuery(string Slug, string LangCode) : IQuery<CustomSectionDetailsDto?>;

internal sealed class GetCustomSectionDetailsQueryHandler(ICustomSectionRepository sections)
    : IQueryHandler<GetCustomSectionDetailsQuery, CustomSectionDetailsDto?>
{
    public async Task<CustomSectionDetailsDto?> HandleAsync(GetCustomSectionDetailsQuery query, CancellationToken cancellationToken = default)
    {
        var section = await sections.GetBySlugAsync(query.Slug, query.LangCode, cancellationToken);
        return section?.ToCustomSectionDetailsDto(query.LangCode);
    }
}
