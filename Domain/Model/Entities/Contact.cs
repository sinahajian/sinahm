using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Enums;

namespace sinahm.Domain.Model.Entities;

public class Contact : OrderBaseEntity
{
    public ContactType Type { get; set; }

    public string Value { get; set; } = string.Empty;

    public string? Url { get; set; }
}