using SinaHM.Domain.Common;
using SinaHM.Domain.Enums;

namespace SinaHM.Domain.Entities;

public class Language : SortableEntity
{
    public string Name { get; set; } = string.Empty;

    public LanguageLevel Level { get; set; }

    public string? Certificate { get; set; }
}
