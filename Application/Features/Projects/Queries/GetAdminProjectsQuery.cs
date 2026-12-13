using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Projects;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Projects.Queries;

/// <summary>Admin: every project, hidden ones too, with all translations.</summary>
public sealed record GetAdminProjectsQuery : IQuery<IReadOnlyList<ProjectAdminDto>>;

/// <summary>Admin: one project, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminProjectByIdQuery(int Id) : IQuery<ProjectAdminDto>;

internal sealed class AdminProjectQueryHandler(IProjectRepository projects)
    : IQueryHandler<GetAdminProjectsQuery, IReadOnlyList<ProjectAdminDto>>,
      IQueryHandler<GetAdminProjectByIdQuery, ProjectAdminDto>
{
    public async Task<IReadOnlyList<ProjectAdminDto>> HandleAsync(GetAdminProjectsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await projects.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(p => p.ToAdminDto()).ToList();
    }

    public async Task<ProjectAdminDto> HandleAsync(GetAdminProjectByIdQuery query, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), query.Id);
        return project.ToAdminDto();
    }
}
