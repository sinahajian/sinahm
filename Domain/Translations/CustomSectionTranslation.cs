using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class CustomSectionTranslation : TranslationEntity
{
    public int CustomSectionId { get; set; }

    public CustomSection CustomSection { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
