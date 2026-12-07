using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Entities;
using SinaHM.Domain.Interfaces.Repositories;
using SinaHM.Domain.Translations;

namespace SinaHM.Data.Repositories;

public class CustomSectionRepository(SinaHMDbContext context)
    : TranslatableRepository<CustomSection, CustomSectionTranslation>(context), ICustomSectionRepository
{
    public async Task<CustomSection?> GetBySlugAsync(string slug, string langCode, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = CustomSection.NormalizeSlug(slug);

        return await LocalizedQuery(langCode)
            .Where(s => s.IsVisible && s.Slug == normalizedSlug)
            .Include(s => s.Items.Where(i => i.IsVisible).OrderBy(i => i.DisplayOrder))
                .ThenInclude(i => i.Translations.AsQueryable().Where(TranslationFilter.For<CustomSectionItemTranslation>(langCode)))
                .ThenInclude(t => t.SupportedLanguage)
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CustomSection>> GetDockSectionsAsync(string langCode, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode).Where(s => s.ShowInDock))
            .ToListAsync(cancellationToken);

    public async Task<bool> IsSlugTakenAsync(string slug, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = CustomSection.NormalizeSlug(slug);
        return await DbSet.AnyAsync(s => s.Slug == normalizedSlug && (excludeId == null || s.Id != excludeId), cancellationToken);
    }
}
