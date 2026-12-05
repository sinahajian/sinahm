using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Projects;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Projects.Queries;

/// <summary>Visible projects for the list / cards. Set <paramref name="FeaturedOnly"/> for the home page.</summary>
public sealed record GetProjectNamesQuery(string LangCode, bool FeaturedOnly = false) : IQuery<IReadOnlyList<ProjectNameDto>>;

internal sealed class GetProjectNamesQueryHandler(IProjectRepository projects)
    : IQueryHandler<GetProjectNamesQuery, IReadOnlyList<ProjectNameDto>>
{
    public async Task<IReadOnlyList<ProjectNameDto>> HandleAsync(GetProjectNamesQuery query, CancellationToken cancellationToken = default)
    {
        var result = query.FeaturedOnly
            ? await projects.GetFeaturedAsync(query.LangCode, cancellationToken)
            : await projects.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);

        return result.Select(p => p.ToProjectNameDto(query.LangCode)).ToList();
    }
}
