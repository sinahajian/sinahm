using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Educations;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Educations.Queries;

/// <summary>Admin: every education, hidden ones too, with all translations.</summary>
public sealed record GetAdminEducationsQuery : IQuery<IReadOnlyList<EducationAdminDto>>;

/// <summary>Admin: one education, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminEducationByIdQuery(int Id) : IQuery<EducationAdminDto>;

internal sealed class AdminEducationQueryHandler(IEducationRepository educations)
    : IQueryHandler<GetAdminEducationsQuery, IReadOnlyList<EducationAdminDto>>,
      IQueryHandler<GetAdminEducationByIdQuery, EducationAdminDto>
{
    public async Task<IReadOnlyList<EducationAdminDto>> HandleAsync(GetAdminEducationsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await educations.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(e => e.ToAdminDto()).ToList();
    }

    public async Task<EducationAdminDto> HandleAsync(GetAdminEducationByIdQuery query, CancellationToken cancellationToken = default)
    {
        var education = await educations.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Education), query.Id);
        return education.ToAdminDto();
    }
}
