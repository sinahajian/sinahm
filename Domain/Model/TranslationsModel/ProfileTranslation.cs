using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Entities;

namespace sinahm.Domain.Model.TranslationsModel;

public class ProfileTranslation : BaseTranslationEntity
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
