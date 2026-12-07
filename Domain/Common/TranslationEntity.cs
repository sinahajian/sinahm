using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Common;

/// <summary>
/// Base class of every translation row (e.g. ProjectTranslation).
/// One row holds the texts of one entity in one language.
/// </summary>
public abstract class TranslationEntity : BaseEntity
{
    public int SupportedLanguageId { get; set; }

    public SupportedLanguage SupportedLanguage { get; set; } = null!;
}
