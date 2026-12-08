using SinaHM.Application.Common.Exceptions;

namespace SinaHM.Application.Common.Validation;

/// <summary>Collects all validation errors, then throws one <see cref="ValidationException"/>.</summary>
internal sealed class ValidationBuilder
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var messages))
            _errors[field] = messages = [];
        messages.Add(message);
    }

    public void WebUrl(string? value, string field, bool allowLocal = false)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        value = value.Trim();
        if (allowLocal && value.StartsWith('/') && !value.StartsWith("//") && !value.Contains('\\')) return;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var url)
            || (url.Scheme != "https" && url.Scheme != "http")
            || !string.IsNullOrEmpty(url.UserInfo))
            Add(field, "Must be an HTTP(S) URL" + (allowLocal ? " or a local path starting with /." : "."));
    }

    public void Required(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            Add(field, "This field is required.");
    }

    public TEnum RequiredEnum<TEnum>(string? value, string field) where TEnum : struct, Enum
    {
        if (TryParseEnum<TEnum>(value, out var result))
            return result;

        Add(field, $"Must be one of: {string.Join(", ", Enum.GetNames<TEnum>())}.");
        return default;
    }

    public TEnum? OptionalEnum<TEnum>(string? value, string field) where TEnum : struct, Enum
        => string.IsNullOrWhiteSpace(value) ? null : RequiredEnum<TEnum>(value, field);

    /// <summary>Adds an error on <paramref name="field"/> if end is before start.</summary>
    public void DateRange<T>(T? start, T? end, string field) where T : struct, IComparable<T>
    {
        if (start is { } s && end is { } e && e.CompareTo(s) < 0)
            Add(field, "Must not be before the start date.");
    }

    /// <summary>Runs <paramref name="validate"/> for each item with a field prefix like "Translations[0]".</summary>
    public void ForEach<T>(IReadOnlyList<T>? items, string collection, Action<T, string> validate)
    {
        if (items is null) return;
        for (var i = 0; i < items.Count; i++)
            validate(items[i], $"{collection}[{i}]");
    }

    public void ThrowIfInvalid()
    {
        if (_errors.Count > 0)
            throw new ValidationException(_errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));
    }

    // Accepts names only ("Expert", case-insensitive), not numbers like "5".
    private static bool TryParseEnum<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum
        => Enum.TryParse(value?.Trim(), ignoreCase: true, out result)
           && Enum.IsDefined(result)
           && !int.TryParse(value, out _);
}
