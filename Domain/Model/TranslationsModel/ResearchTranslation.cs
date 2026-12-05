using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class ResearchTranslation : BaseTranslationEntity
{
    public int ResearchId { get; set; }

    public Research Research { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Abstract { get; set; } = string.Empty;

    public List<string> Keywords { get; set; } = new();
}
