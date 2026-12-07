using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Common;

/// <summary>An entity whose texts live in translation rows, one per language.</summary>
public interface ITranslatable<TTranslation> where TTranslation : TranslationEntity
{
    List<TTranslation> Translations { get; }
}

public static class TranslatableExtensions
{
    /// <summary>
    /// Picks the translation for <paramref name="langCode"/>. If it is missing, falls back to the
    /// default language, then to any translation. Needs Translation.SupportedLanguage to be loaded.
    /// </summary>
    public static TTranslation? GetTranslation<TTranslation>(this ITranslatable<TTranslation> entity, string langCode)
        where TTranslation : TranslationEntity
    {
        var code = SupportedLanguage.NormalizeCode(langCode);
        return entity.Translations.FirstOrDefault(t => t.SupportedLanguage?.Code == code)
               ?? entity.Translations.FirstOrDefault(t => t.SupportedLanguage?.IsDefault == true)
               ?? entity.Translations.FirstOrDefault();
    }
}
