using SinaHM.Domain.Common;
using SinaHM.Domain.Enums;

namespace SinaHM.Domain.Entities;

public class Contact : SortableEntity
{
    public ContactType Type { get; set; }

    public string Value { get; set; } = string.Empty;

    public string? Url { get; set; }
}
