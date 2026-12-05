using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.TranslationsModel;

namespace sinahm.Domain.Model.Entities;

public class Profile : OrderBaseEntity, ITranslatable<ProfileTranslation>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsAvailable { get; set; }

    public string? PhotoUrl { get; set; }

    public List<ProfileTranslation> Translations { get; set; } = new();
}