using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Educations;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Educations.Queries;

public sealed record GetEducationQuery(string LangCode) : IQuery<IReadOnlyList<EducationDto>>;

internal sealed class GetEducationQueryHandler(IEducationRepository educations)
    : IQueryHandler<GetEducationQuery, IReadOnlyList<EducationDto>>
{
    public async Task<IReadOnlyList<EducationDto>> HandleAsync(GetEducationQuery query, CancellationToken cancellationToken = default)
    {
        var result = await educations.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);
        return result.Select(e => e.ToEducationDto(query.LangCode)).ToList();
    }
}
