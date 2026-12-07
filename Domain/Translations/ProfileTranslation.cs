using SinaHM.Domain.Common;
using SinaHM.Domain.Entities;

namespace SinaHM.Domain.Translations;

public class ProfileTranslation : TranslationEntity
{
    public int ProfileId { get; set; }

    public Profile Profile { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string AboutMe { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public List<string> Hobbies { get; set; } = new();

    public string? ResumeUrl { get; set; }
}
