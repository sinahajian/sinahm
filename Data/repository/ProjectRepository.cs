using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.Enums;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class ProjectRepository : TranslatableRepository<Project, ProjectTranslation>, IProjectRepository
{
    public ProjectRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Project>> GetFeaturedAsync(string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(p => p.IsFeatured && p.IsVisible))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Project>> GetByTypeAsync(ProjectType type, string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(p => p.Type == type && p.IsVisible))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Project>> GetBySkillAsync(int skillId, string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(p =>
                (p.TechnologySkills.Any(s => s.Id == skillId) ||
                p.ArchitectureSkills.Any(s => s.Id == skillId)) && p.IsVisible))
            .ToListAsync(cancellationToken);

    /// <summary>Tracked, with all translations and both skill lists – for updating.</summary>
    public override async Task<Project?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(p => p.Translations).ThenInclude(t => t.SupportedLanguage)
            .Include(p => p.TechnologySkills)
            .Include(p => p.ArchitectureSkills)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    /// <summary>Also loads both skill lists with their translations.</summary>
    protected override IQueryable<Project> LocalizedQuery(string langCode)
    {
        var code = NormalizeCode(langCode);

        return base.LocalizedQuery(langCode)
            .Include(p => p.TechnologySkills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.Where(t => t.SupportedLanguage.NormalizedCode == code || t.SupportedLanguage.IsDefault))
                .ThenInclude(t => t.SupportedLanguage)
            .Include(p => p.ArchitectureSkills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.Where(t => t.SupportedLanguage.NormalizedCode == code || t.SupportedLanguage.IsDefault))
                .ThenInclude(t => t.SupportedLanguage)
            .AsSplitQuery();
    }
}
