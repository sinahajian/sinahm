using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class SkillRepository : TranslatableRepository<Skill, SkillTranslation>, ISkillRepository
{
    public SkillRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Skill>> GetTreeAsync(string langCode, CancellationToken cancellationToken = default)
    {
        // Load every visible skill in one query; identity resolution links Parent/Children for us.
        var all = await Ordered(LocalizedQuery(langCode).AsNoTrackingWithIdentityResolution())
            .ToListAsync(cancellationToken);

        return all.Where(s => s.ParentId == null).ToList();
    }

    public async Task<IReadOnlyList<Skill>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        return await DbSet.Where(s => idList.Contains(s.Id)).ToListAsync(cancellationToken);
    }

    public async Task<bool> HasChildrenAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(s => s.ParentId == id, cancellationToken);
}
