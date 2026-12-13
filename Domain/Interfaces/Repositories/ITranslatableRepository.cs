using SinaHM.Domain.Common;

namespace SinaHM.Domain.Interfaces.Repositories;

/// <summary>
/// Repository for an entity that has translations.
/// "Localized" methods load only the translations for the requested language
/// plus the default language (as a fallback) – use entity.GetTranslation(langCode) to pick one.
/// </summary>
public interface ITranslatableRepository<TEntity> : ISortableRepository<TEntity> where TEntity : SortableEntity
{
    /// <summary>Returns null for hidden entities unless <paramref name="includeHidden"/> is true.</summary>
    Task<TEntity?> GetLocalizedByIdAsync(int id, string langCode, bool includeHidden = false, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> GetAllLocalizedAsync(string langCode, bool includeHidden = false, CancellationToken cancellationToken = default);

    /// <summary>Tracked entity with every translation – for admin editing.</summary>
    Task<TEntity?> GetWithAllTranslationsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Read-only: every entity, hidden ones too, loaded like <see cref="GetWithAllTranslationsAsync"/> – the admin list.</summary>
    Task<IReadOnlyList<TEntity>> GetAllWithAllTranslationsAsync(CancellationToken cancellationToken = default);
}
