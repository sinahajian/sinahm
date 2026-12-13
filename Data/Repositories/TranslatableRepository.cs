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

    /// <summary>Tracked, with every translation – used by Update commands and the admin detail.</summary>
    public virtual async Task<TEntity?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await EditingQuery().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllWithAllTranslationsAsync(CancellationToken cancellationToken = default)
        => await Ordered(EditingQuery().AsNoTracking(), includeHidden: true).ToListAsync(cancellationToken);

    /// <summary>
    /// Everything a save request replaces: every translation, also of disabled languages.
    /// Override to include more (call base first).
    /// </summary>
    protected virtual IQueryable<TEntity> EditingQuery()
        => DbSet
            .Include(e => e.Translations).ThenInclude(t => t.SupportedLanguage);

    /// <summary>Read-only query with the visitor's translations. Override to include more (call base first).</summary>
    protected virtual IQueryable<TEntity> LocalizedQuery(string langCode)
        => DbSet
            .AsNoTracking()
            .Include(e => e.Translations.AsQueryable().Where(TranslationFilter.For<TTranslation>(langCode)))
            .ThenInclude(t => t.SupportedLanguage);
}
