using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Queries;

/// <summary>Admin: every item of every custom section, hidden ones too, with all translations.</summary>
public sealed record GetAdminCustomSectionItemsQuery : IQuery<IReadOnlyList<CustomSectionItemAdminDto>>;

/// <summary>Admin: one custom section item, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminCustomSectionItemByIdQuery(int Id) : IQuery<CustomSectionItemAdminDto>;

internal sealed class AdminCustomSectionItemQueryHandler(ICustomSectionItemRepository customSectionItems)
    : IQueryHandler<GetAdminCustomSectionItemsQuery, IReadOnlyList<CustomSectionItemAdminDto>>,
      IQueryHandler<GetAdminCustomSectionItemByIdQuery, CustomSectionItemAdminDto>
{
    public async Task<IReadOnlyList<CustomSectionItemAdminDto>> HandleAsync(GetAdminCustomSectionItemsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await customSectionItems.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(i => i.ToAdminDto()).ToList();
    }

    public async Task<CustomSectionItemAdminDto> HandleAsync(GetAdminCustomSectionItemByIdQuery query, CancellationToken cancellationToken = default)
    {
        var customSectionItem = await customSectionItems.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomSectionItem), query.Id);
        return customSectionItem.ToAdminDto();
    }
}
