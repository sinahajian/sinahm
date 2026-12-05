using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class WorkExperienceRepository : TranslatableRepository<WorkExperience, WorkExperienceTranslation>, IWorkExperienceRepository
{
    public WorkExperienceRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<WorkExperience>> GetCurrentAsync(string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(w => w.EndDate == null))
            .ToListAsync(cancellationToken);

    /// <summary>Tracked, with all translations and skills – for updating.</summary>
    public override async Task<WorkExperience?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(w => w.Translations).ThenInclude(t => t.SupportedLanguage)
            .Include(w => w.Skills)
            .AsSplitQuery()
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    /// <summary>Also loads the skills with their translations.</summary>
    protected override IQueryable<WorkExperience> LocalizedQuery(string langCode)
    {
        var code = NormalizeCode(langCode);

        return base.LocalizedQuery(langCode)
            .Include(w => w.Skills.Where(s => s.IsVisible))
                .ThenInclude(s => s.Translations.Where(t => t.SupportedLanguage.NormalizedCode == code || t.SupportedLanguage.IsDefault))
                .ThenInclude(t => t.SupportedLanguage)
            .AsSplitQuery();
    }
}
