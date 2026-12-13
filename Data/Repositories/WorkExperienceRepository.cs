using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class WorkExperienceRepository(SinaHMDbContext context)
    : TranslatableRepository<WorkExperience, WorkExperienceTranslation>(context), IWorkExperienceRepository
{
    /// <summary>Also loads the skills, hidden skills too: an update replaces them.</summary>
    protected override IQueryable<WorkExperience> EditingQuery()
        => base.EditingQuery()
            .Include(w => w.Skills)
            .AsSplitQuery();

    /// <summary>Also loads the visible skills with their translations.</summary>
    protected override IQueryable<WorkExperience> LocalizedQuery(string langCode)
        => base.LocalizedQuery(langCode)
            .Include(w => w.Skills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.AsQueryable().Where(TranslationFilter.For<SkillTranslation>(langCode)))
                .ThenInclude(t => t.SupportedLanguage)
            .AsSplitQuery();
}
