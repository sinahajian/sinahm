using SinaHM.Application.Abstractions.Messaging;
using SinaHM.Application.Common.Exceptions;
using SinaHM.Application.Mappings;
using SinaHM.Contracts.Skills;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Application.Features.Skills.Queries;

/// <summary>Admin: every skill as a flat list (ParentId gives the tree), hidden ones too, with all translations.</summary>
public sealed record GetAdminSkillsQuery : IQuery<IReadOnlyList<SkillAdminDto>>;

/// <summary>Admin: one skill, hidden or not. Unknown id → <see cref="NotFoundException"/>.</summary>
public sealed record GetAdminSkillByIdQuery(int Id) : IQuery<SkillAdminDto>;

internal sealed class AdminSkillQueryHandler(ISkillRepository skills)
    : IQueryHandler<GetAdminSkillsQuery, IReadOnlyList<SkillAdminDto>>,
      IQueryHandler<GetAdminSkillByIdQuery, SkillAdminDto>
{
    public async Task<IReadOnlyList<SkillAdminDto>> HandleAsync(GetAdminSkillsQuery query, CancellationToken cancellationToken = default)
    {
        var result = await skills.GetAllWithAllTranslationsAsync(cancellationToken);
        return result.Select(s => s.ToAdminDto()).ToList();
    }

    public async Task<SkillAdminDto> HandleAsync(GetAdminSkillByIdQuery query, CancellationToken cancellationToken = default)
    {
        var skill = await skills.GetWithAllTranslationsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Skill), query.Id);
        return skill.ToAdminDto();
    }
}
