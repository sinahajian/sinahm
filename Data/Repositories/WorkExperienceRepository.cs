using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class WorkExperienceRepository(SinaHMDbContext context)
    : TranslatableRepository<WorkExperience, WorkExperienceTranslation>(context), IWorkExperienceRepository
{
    /// <summary>Tracked, with all translations and skills – used by UpdateWorkExperienceCommand.</summary>
    public override async Task<WorkExperience?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(w => w.Translations).ThenInclude(t => t.SupportedLanguage)
            .Include(w => w.Skills)
            .AsSplitQuery()
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    /// <summary>Also loads the visible skills with their translations.</summary>
    protected override IQueryable<WorkExperience> LocalizedQuery(string langCode)
        => base.LocalizedQuery(langCode)
            .Include(w => w.Skills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.AsQueryable().Where(TranslationFilter.For<SkillTranslation>(langCode)))
                .ThenInclude(t => t.SupportedLanguage)
            .AsSplitQuery();
}
