using Microsoft.EntityFrameworkCore;
using SinaHM.Domain.Common;
using SinaHM.Domain.Interfaces.Repositories;

namespace SinaHM.Data.Repositories;

/// <summary>
/// Repository for entities with translations.
/// "Localized" methods are read-only and load only the translations a visitor needs (see <see cref="TranslationFilter"/>).
/// </summary>
public class TranslatableRepository<TEntity, TTranslation>(SinaHMDbContext context)
    : SortableRepository<TEntity>(context), ITranslatableRepository<TEntity>
    where TEntity : SortableEntity, ITranslatable<TTranslation>
    where TTranslation : TranslationEntity
{
    public virtual async Task<TEntity?> GetLocalizedByIdAsync(int id, string langCode, bool includeHidden = false, CancellationToken cancellationToken = default)
        => await LocalizedQuery(langCode)
            .FirstOrDefaultAsync(e => e.Id == id && (includeHidden || e.IsVisible), cancellationToken);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllLocalizedAsync(string langCode, bool includeHidden = false, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode), includeHidden).ToListAsync(cancellationToken);

    /// <summary>Tracked, with every translation – used by Update commands.</summary>
    public virtual async Task<TEntity?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(e => e.Translations).ThenInclude(t => t.SupportedLanguage)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    /// <summary>Read-only query with the visitor's translations. Override to include more (call base first).</summary>
    protected virtual IQueryable<TEntity> LocalizedQuery(string langCode)
        => DbSet
            .AsNoTracking()
            .Include(e => e.Translations.AsQueryable().Where(TranslationFilter.For<TTranslation>(langCode)))
            .ThenInclude(t => t.SupportedLanguage);
}
