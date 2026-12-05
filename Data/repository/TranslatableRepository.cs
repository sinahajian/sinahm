using Microsoft.EntityFrameworkCore;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Common;

namespace sinahm.Data.Repositories;

public class TranslatableRepository<TEntity, TTranslation> : OrderRepository<TEntity>, ITranslatableRepository<TEntity>
    where TEntity : OrderBaseEntity, ITranslatable<TTranslation>
    where TTranslation : BaseTranslationEntity
{
    public TranslatableRepository(SinahmDbContext context) : base(context)
    {
    }

    public virtual async Task<TEntity?> GetLocalizedByIdAsync(int id, string langCode, bool includeHidden = false, CancellationToken cancellationToken = default)
        => await LocalizedQuery(langCode)
            .FirstOrDefaultAsync(e => e.Id == id && (includeHidden || e.IsVisible), cancellationToken);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllLocalizedAsync(string langCode, bool includeHidden = false, CancellationToken cancellationToken = default)
        => await Ordered(LocalizedQuery(langCode), includeHidden).ToListAsync(cancellationToken);

    public virtual async Task<TEntity?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(e => e.Translations)
            .ThenInclude(t => t.SupportedLanguage)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    /// <summary>
    /// Read-only query that loads only the translations for <paramref name="langCode"/>
    /// and the default language. Override to add more includes (call base first).
    /// </summary>
    protected virtual IQueryable<TEntity> LocalizedQuery(string langCode)
    {
        var code = NormalizeCode(langCode);

        return DbSet
            .AsNoTracking()
            .Include(e => e.Translations.Where(t => t.SupportedLanguage.NormalizedCode == code || t.SupportedLanguage.IsDefault))
            .ThenInclude(t => t.SupportedLanguage);
    }

    protected static string NormalizeCode(string langCode) => langCode.Trim().ToLowerInvariant();
}
