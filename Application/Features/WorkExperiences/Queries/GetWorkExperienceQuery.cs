using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.WorkExperiences;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.WorkExperiences.Queries;

public sealed record GetWorkExperienceQuery(string LangCode) : IQuery<IReadOnlyList<WorkExperienceDto>>;

internal sealed class GetWorkExperienceQueryHandler(IWorkExperienceRepository workExperiences)
    : IQueryHandler<GetWorkExperienceQuery, IReadOnlyList<WorkExperienceDto>>
{
    public async Task<IReadOnlyList<WorkExperienceDto>> HandleAsync(GetWorkExperienceQuery query, CancellationToken cancellationToken = default)
    {
        var result = await workExperiences.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);
        return result.Select(w => w.ToWorkExperienceDto(query.LangCode)).ToList();
    }
}
