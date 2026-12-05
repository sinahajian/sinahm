using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class CustomSectionItemTranslation : BaseTranslationEntity
{
    public int CustomSectionItemId { get; set; }

    public CustomSectionItem CustomSectionItem { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
