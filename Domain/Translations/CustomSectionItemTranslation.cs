using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class CustomSectionItemTranslation : TranslationEntity
{
    public int CustomSectionItemId { get; set; }

    public CustomSectionItem CustomSectionItem { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
