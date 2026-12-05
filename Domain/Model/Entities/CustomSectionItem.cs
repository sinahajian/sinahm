using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class CustomSectionItem : OrderBaseEntity, ITranslatable<CustomSectionItemTranslation>
{
    public int CustomSectionId { get; set; }

    public CustomSection Section { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string? Link { get; set; }

    public List<CustomSectionItemTranslation> Translations { get; set; } = new();
}
