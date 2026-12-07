using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Data.Seeding;

/// <summary>Small helpers for the three translations included in the resume seed.</summary>
internal static class ResumeTranslations
{
    public static string Text(string code, string english, string german, string persian)
        => code switch { "de" => german, "fa" => persian, _ => english };

    public static List<T> Create<T>(IReadOnlyList<SupportedLanguage> languages, Func<string, T> create)
        where T : TranslationEntity
        => languages.Select(language =>
        {
            var translation = create(language.Code);
            translation.SupportedLanguage = language;
            return translation;
        }).ToList();
}
