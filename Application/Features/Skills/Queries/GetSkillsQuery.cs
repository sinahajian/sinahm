using sinahm.Application.Abstractions.Messaging;
using sinahm.Application.Mappings;
using sinahm.Contracts.Skills;
using sinahm.Domain.Interfaces.Repositories;

namespace sinahm.Application.Features.Skills.Queries;

/// <summary>Visible skills as a tree (root skills with their children).</summary>
public sealed record GetSkillsQuery(string LangCode) : IQuery<IReadOnlyList<SkillDto>>;

internal sealed class GetSkillsQueryHandler(ISkillRepository skills)
    : IQueryHandler<GetSkillsQuery, IReadOnlyList<SkillDto>>
{
    public async Task<IReadOnlyList<SkillDto>> HandleAsync(GetSkillsQuery query, CancellationToken cancellationToken = default)
    {
        var roots = await skills.GetTreeAsync(query.LangCode, cancellationToken);
        return roots.Select(s => s.ToSkillDto(query.LangCode)).ToList();
    }
}
