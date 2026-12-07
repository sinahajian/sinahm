using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Projects;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Projects.Queries;

/// <summary>One visible project with its skills. Null if not found or hidden.</summary>
public sealed record GetProjectDetailsQuery(int Id, string LangCode) : IQuery<ProjectDetailsDto?>;

internal sealed class GetProjectDetailsQueryHandler(IProjectRepository projects)
    : IQueryHandler<GetProjectDetailsQuery, ProjectDetailsDto?>
{
    public async Task<ProjectDetailsDto?> HandleAsync(GetProjectDetailsQuery query, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetLocalizedByIdAsync(query.Id, query.LangCode, cancellationToken: cancellationToken);
        return project?.ToProjectDetailsDto(query.LangCode);
    }
}
