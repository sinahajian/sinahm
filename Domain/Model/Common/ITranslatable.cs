namespace sinahm.Domain.Model.Common;

/// <summary>
/// An entity whose text lives in per-language translation rows.
/// </summary>
public interface ITranslatable<TTranslation> where TTranslation : BaseTranslationEntity
{
    List<TTranslation> Translations { get; }
}

public static class TranslatableExtensions
{
    /// <summary>
    /// Returns the translation for <paramref name="langCode"/>, falling back to the
    /// default language, then to any translation. Needs Translation.SupportedLanguage loaded.
    /// </summary>
    public static TTranslation? GetTranslation<TTranslation>(this ITranslatable<TTranslation> entity, string langCode)
        where TTranslation : BaseTranslationEntity
        => entity.Translations.FirstOrDefault(t => string.Equals(t.SupportedLanguage?.NormalizedCode, langCode.Trim(), StringComparison.OrdinalIgnoreCase))
           ?? entity.Translations.FirstOrDefault(t => t.SupportedLanguage?.IsDefault == true)
           ?? entity.Translations.FirstOrDefault();
}
