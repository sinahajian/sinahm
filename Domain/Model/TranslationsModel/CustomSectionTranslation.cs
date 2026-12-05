using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class CustomSectionTranslation : BaseTranslationEntity
{
    public int CustomSectionId { get; set; }

    public CustomSection CustomSection { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
