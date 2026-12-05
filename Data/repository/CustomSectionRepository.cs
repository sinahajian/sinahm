using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Entities;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Data.Repositories;

public class CustomSectionRepository : TranslatableRepository<CustomSection, CustomSectionTranslation>, ICustomSectionRepository
{
    public CustomSectionRepository(SinahmDbContext context) : base(context)
    {
    }

    public async Task<CustomSection?> GetBySlugAsync(string slug, string langCode, CancellationToken cancellationToken = default)
    {
        var code = NormalizeCode(langCode);
        var normalizedSlug = CustomSection.NormalizeSlug(slug);

        return await LocalizedQuery(langCode)
            .Where(s => s.IsVisible && s.Slug == normalizedSlug)
            .Include(s => s.Items.Where(i => i.IsVisible).OrderBy(i => i.DisplayOrder))
                .ThenInclude(i => i.Translations.Where(t => t.SupportedLanguage.NormalizedCode == code || t.SupportedLanguage.IsDefault))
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
