using SinaHM.Domain.Common;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class CustomSectionItem : SortableEntity, ITranslatable<CustomSectionItemTranslation>
{
    public int CustomSectionId { get; set; }

    public CustomSection Section { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string? Link { get; set; }

    public List<CustomSectionItemTranslation> Translations { get; set; } = new();
}
