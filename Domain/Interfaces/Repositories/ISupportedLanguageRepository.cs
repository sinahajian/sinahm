using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Interfaces.Repositories;

public interface ISupportedLanguageRepository : ISortableRepository<SupportedLanguage>
{
    /// <summary>Only enabled languages; null for unknown or disabled codes.</summary>
    Task<SupportedLanguage?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupportedLanguage>> GetEnabledAsync(CancellationToken cancellationToken = default);

    /// <summary>True if any translation row uses this language.</summary>
    Task<bool> HasTranslationsAsync(int id, CancellationToken cancellationToken = default);
}
