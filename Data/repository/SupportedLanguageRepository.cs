using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;

namespace sinahm.Data.Repositories;

public class SupportedLanguageRepository : OrderRepository<SupportedLanguage>, ISupportedLanguageRepository
{
    public SupportedLanguageRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<SupportedLanguage?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToLowerInvariant();
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(l => l.IsEnabled && l.NormalizedCode == normalized, cancellationToken);
    }

    public async Task<SupportedLanguage?> GetDefaultAsync(CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(l => l.IsDefault, cancellationToken);

    public async Task<IReadOnlyList<SupportedLanguage>> GetEnabledAsync(CancellationToken cancellationToken = default)
        => await Ordered(DbSet.AsNoTracking().Where(l => l.IsEnabled))
            .ToListAsync(cancellationToken);

    public async Task<bool> HasTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await Context.ProfileTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.SkillTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.EducationTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.WorkExperienceTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.ProjectTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.ResearchTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.CertificationTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.CustomSectionTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken)
           || await Context.CustomSectionItemTranslations.AnyAsync(t => t.SupportedLanguageId == id, cancellationToken);
}
