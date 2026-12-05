using sinahm.Domain.Model.Common;
using sinahm.Domain.Model.Enums;

namespace sinahm.Domain.Model.Entities;

public class Language : OrderBaseEntity
{
    public string Name { get; set; } = string.Empty;

    public LanguageLevel Level { get; set; }

    public string? Certificate { get; set; }
}