using SinaHM.Domain.Common;
using SinaHM.Domain.Translations;

namespace SinaHM.Domain.Entities;

public class Profile : SortableEntity, ITranslatable<ProfileTranslation>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public bool IsAvailable { get; set; }

    public string? PhotoUrl { get; set; }

    public List<ProfileTranslation> Translations { get; set; } = new();
}
