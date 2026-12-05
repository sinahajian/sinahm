namespace sinahm.Domain.Model.Common;

public abstract class OrderBaseEntity : BaseEntity
{
    public int DisplayOrder { get; set; }

    public bool IsVisible { get; set; } = true;
}