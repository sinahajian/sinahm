namespace SinaHM.Domain.Common;

/// <summary>An entity the admin can sort and hide on the public site.</summary>
public abstract class SortableEntity : BaseEntity
{
    /// <summary>Lower numbers are shown first.</summary>
    public int DisplayOrder { get; set; }

    /// <summary>False = hidden from visitors, but kept in the database.</summary>
    public bool IsVisible { get; set; } = true;
}
