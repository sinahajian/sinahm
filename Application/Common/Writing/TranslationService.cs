using sinahm.Application.Common.Validation;
using sinahm.Contracts.Common;
using sinahm.Domain.Interfaces.Repositories;
using sinahm.Domain.Model.Common;

namespace sinahm.Application.Common.Writing;

internal sealed class TranslationService(ISupportedLanguageRepository languages)
{
    /// <summary>
    /// Checks the translations of a request and returns language code → SupportedLanguage id.
    /// Rules: at least one translation, known language codes, no duplicates,
    /// and a translation for the default language (it is the fallback for every visitor).
    /// Disabled languages are allowed, so you can prepare a language before enabling it.
    /// </summary>
    public async Task<IReadOnlyDictionary<string, int>> ResolveAsync<TRequest>(
        IReadOnlyList<TRequest>? translations, ValidationBuilder validation, CancellationToken cancellationToken)
        where TRequest : ITranslationRequest
    {
        var result = new Dictionary<string, int>();
        if (translations is null || translations.Count == 0)
        {
            validation.Add("Translations", "At least one translation is required.");
            return result;
        }

        var all = await languages.GetAllAsync(includeHidden: true, cancellationToken);
        var idByCode = all.ToDictionary(l => l.NormalizedCode, l => l.Id);

        for (var i = 0; i < translations.Count; i++)
        {
            var code = NormalizeCode(translations[i].LangCode);
            if (!idByCode.TryGetValue(code, out var id))
                validation.Add($"Translations[{i}].LangCode", $"Unknown language '{translations[i].LangCode}'.");
            else if (!result.TryAdd(code, id))
                validation.Add($"Translations[{i}].LangCode", $"Language '{code}' is used more than once.");
        }

        var defaultLanguage = all.FirstOrDefault(l => l.IsDefault);
        if (defaultLanguage is not null && !result.ContainsKey(defaultLanguage.NormalizedCode))
            validation.Add("Translations", $"A translation for the default language '{defaultLanguage.NormalizedCode}' is required.");

        return result;
    }

    /// <summary>
    /// Makes <paramref name="target"/> match the request: updates existing languages,
    /// adds new ones and removes languages that are no longer in the request.
    /// Call only after <see cref="ResolveAsync"/> succeeded.
    /// </summary>
    public static void Sync<TTranslation, TRequest>(
        List<TTranslation> target,
        IReadOnlyList<TRequest> requests,
        IReadOnlyDictionary<string, int> languageIds,
        Action<TTranslation, TRequest> map)
        where TTranslation : BaseTranslationEntity, new()
        where TRequest : ITranslationRequest
    {
        var wanted = requests.ToDictionary(r => languageIds[NormalizeCode(r.LangCode)]);

        target.RemoveAll(t => !wanted.ContainsKey(t.SupportedLanguageId));

        foreach (var (languageId, request) in wanted)
        {
            var translation = target.FirstOrDefault(t => t.SupportedLanguageId == languageId);
            if (translation is null)
            {
                translation = new TTranslation { SupportedLanguageId = languageId };
                target.Add(translation);
            }

            map(translation, request);
        }
    }

    private static string NormalizeCode(string? code) => (code ?? string.Empty).Trim().ToLowerInvariant();
}
