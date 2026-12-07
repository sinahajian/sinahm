using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Queries;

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
