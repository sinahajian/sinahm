using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Researches;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Researches.Queries;

public sealed record GetResearchQuery(string LangCode) : IQuery<IReadOnlyList<ResearchDto>>;

internal sealed class GetResearchQueryHandler(IResearchRepository researches)
    : IQueryHandler<GetResearchQuery, IReadOnlyList<ResearchDto>>
{
    public async Task<IReadOnlyList<ResearchDto>> HandleAsync(GetResearchQuery query, CancellationToken cancellationToken = default)
    {
        var result = await researches.GetAllLocalizedAsync(query.LangCode, cancellationToken: cancellationToken);
        return result.Select(r => r.ToResearchDto(query.LangCode)).ToList();
    }
}
