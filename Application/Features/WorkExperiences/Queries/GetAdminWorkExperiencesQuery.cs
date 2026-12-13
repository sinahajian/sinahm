using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.WorkExperiences;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.WorkExperiences.Queries;

/// <summary>Admin: every work experience, hidden ones too, with all translations.</summary>
public sealed record GetAdminWorkExperiencesQuery : IQuery<IReadOnlyList<WorkExperienceAdminDto>>;

/// <summary>Admin: one work experience, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminWorkExperienceByIdQuery(int Id) : IQuery<WorkExperienceAdminDto>;

internal sealed class AdminWorkExperienceQueryHandler(IWorkExperienceRepository workExperiences)
    : IQueryHandler<GetAdminWorkExperiencesQuery, IReadOnlyList<WorkExperienceAdminDto>>,
      IQueryHandler<GetAdminWorkExperienceByIdQuery, WorkExperienceAdminDto>
{
    public async Task<IReadOnlyList<WorkExperienceAdminDto>> HandleAsync(GetAdminWorkExperiencesQuery query, CancellationToken cancellationToken = default)
    {
        var result = await workExperiences.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(w => w.ToAdminDto()).ToList();
    }

    public async Task<WorkExperienceAdminDto> HandleAsync(GetAdminWorkExperienceByIdQuery query, CancellationToken cancellationToken = default)
    {
        var workExperience = await workExperiences.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(WorkExperience), query.Id);
        return workExperience.ToAdminDto();
    }
}
