using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class CustomSection : OrderBaseEntity, ITranslatable<CustomSectionTranslation>
{
    private string _slug = string.Empty;

    /// <summary>Always stored trimmed and lowercase, so "About" and "about" are the same slug.</summary>
    public string Slug
    {
        get => _slug;
        set => _slug = NormalizeSlug(value);
    }

    public static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();

    public string? IconUrl { get; set; }

    public string? CoverImageUrl { get; set; }

    public List<string> Images { get; set; } = new();

    public string? ExternalUrl { get; set; }

    public bool ShowInDock { get; set; }

    public List<CustomSectionItem> Items { get; set; } = new();
    public List<CustomSectionTranslation> Translations { get; set; } = new();
}