using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

public class SupportedLanguageRepository(SinaHMDbContext context)
    : SortableRepository<SupportedLanguage>(context), ISupportedLanguageRepository
{
    public async Task<SupportedLanguage?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = SupportedLanguage.NormalizeCode(code);
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(l => l.IsEnabled && l.Code == normalized, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportedLanguage>> GetEnabledAsync(CancellationToken cancellationToken = default)
        => await Ordered(DbSet.AsNoTracking().Where(l => l.IsEnabled))
            .ToListAsync(cancellationToken);

    public async Task<bool> HasTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await Context.ProfileTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.FavoriteBookTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.SkillTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.EducationTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.WorkExperienceTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.ProjectTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.ResearchTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.CertificationTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.CustomSectionTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.CustomSectionItemTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken);
}
