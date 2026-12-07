using System.Linq.Expressions;
using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Repositories;

/// <summary>
/// The one rule for which translations a visitor gets:
/// the requested language plus the default language (the fallback), and only enabled languages.
/// Use it inside a filtered Include: <c>e.Translations.AsQueryable().Where(TranslationFilter.For&lt;T&gt;(lang))</c>.
/// </summary>
internal static class TranslationFilter
{
    public static Expression<Func<TTranslation, bool>> For<TTranslation>(string langCode)
        where TTranslation : TranslationEntity
    {
        var code = SupportedLanguage.NormalizeCode(langCode);
        return t => (t.SupportedLanguage.Code == code || t.SupportedLanguage.IsDefault)
                    && t.SupportedLanguage.IsEnabled;
    }
}
