using sinahm.Contracts.Common;
using sinahm.Domain.Model.Common;

namespace sinahm.Application.Common.Writing;

internal static class RequestExtensions
{
    /// <summary>Trimmed text, never null.</summary>
    public static string Clean(this string? value) => value?.Trim() ?? string.Empty;

    /// <summary>Trimmed text, or null if empty.</summary>
    public static string? NullIfEmpty(this string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Trimmed items without empty ones.</summary>
    public static List<string> CleanList(this IEnumerable<string?>? values)
        => values?
               .Select(v => v?.Trim())
               .Where(v => !string.IsNullOrEmpty(v))
               .Select(v => v!)
               .ToList()
           ?? [];

    public static void ApplyOrdering(this OrderBaseEntity entity, OrderedRequest request)
    {
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsVisible = request.IsVisible;
    }
}
