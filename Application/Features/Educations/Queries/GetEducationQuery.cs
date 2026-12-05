using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Educations;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Educations.Queries;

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
