using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Interfaces.Repositories;

public interface ISupportedLanguageRepository : IOrderRepository<SupportedLanguage>
{
    Task<SupportedLanguage?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<SupportedLanguage?> GetDefaultAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupportedLanguage>> GetEnabledAsync(CancellationToken cancellationToken = default);

    /// <summary>True if any translation row uses this language.</summary>
    Task<bool> HasTranslationsAsync(int id, CancellationToken cancellationToken = default);
}
