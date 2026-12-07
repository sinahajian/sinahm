using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class ProjectRepository(SinaHMDbContext context)
    : TranslatableRepository<Project, ProjectTranslation>(context), IProjectRepository
{
    public async Task<IReadOnlyList<Project>> GetFeaturedAsync(string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(p => p.IsFeatured))
            .ToListAsync(cancellationToken);

    /// <summary>Tracked, with all translations and both skill lists – used by UpdateProjectCommand.</summary>
    public override async Task<Project?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(p => p.Translations).ThenInclude(t => t.SupportedLanguage)
            .Include(p => p.TechnologySkills)
            .Include(p => p.ArchitectureSkills)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    /// <summary>Also loads both visible skill lists with their translations.</summary>
    protected override IQueryable<Project> LocalizedQuery(string langCode)
        => base.LocalizedQuery(langCode)
            .Include(p => p.TechnologySkills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.AsQueryable().Where(TranslationFilter.For<SkillTranslation>(langCode)))
                .ThenInclude(t => t.SupportedLanguage)
            .Include(p => p.ArchitectureSkills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.AsQueryable().Where(TranslationFilter.For<SkillTranslation>(langCode)))
                .ThenInclude(t => t.SupportedLanguage)
            .AsSplitQuery();
}
