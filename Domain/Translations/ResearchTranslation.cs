using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class ResearchTranslation : TranslationEntity
{
    public int ResearchId { get; set; }

    public Research Research { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Abstract { get; set; } = string.Empty;

    public List<string> Keywords { get; set; } = new();
}
