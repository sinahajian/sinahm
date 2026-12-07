namespace SinaHM.Domain.Common;

/// <summary>Base class of every database entity: just the primary key.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}
