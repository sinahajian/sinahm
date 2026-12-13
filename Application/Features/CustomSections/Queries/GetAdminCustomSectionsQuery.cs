using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.CustomSections;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.CustomSections.Queries;

/// <summary>Admin: every custom section (without items; they have their own list), hidden ones too, with all translations.</summary>
public sealed record GetAdminCustomSectionsQuery : IQuery<IReadOnlyList<CustomSectionAdminDto>>;

/// <summary>Admin: one custom section, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminCustomSectionByIdQuery(int Id) : IQuery<CustomSectionAdminDto>;

internal sealed class AdminCustomSectionQueryHandler(ICustomSectionRepository customSections)
    : IQueryHandler<GetAdminCustomSectionsQuery, IReadOnlyList<CustomSectionAdminDto>>,
      IQueryHandler<GetAdminCustomSectionByIdQuery, CustomSectionAdminDto>
{
    public async Task<IReadOnlyList<CustomSectionAdminDto>> HandleAsync(GetAdminCustomSectionsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await customSections.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(s => s.ToAdminDto()).ToList();
    }

    public async Task<CustomSectionAdminDto> HandleAsync(GetAdminCustomSectionByIdQuery query, CancellationToken cancellationToken = default)
    {
        var customSection = await customSections.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CustomSection), query.Id);
        return customSection.ToAdminDto();
    }
}
