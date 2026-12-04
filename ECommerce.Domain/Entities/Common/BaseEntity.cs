namespace ECommerce.Domain.Entities.Common;

public abstract class BaseEntity<TKey>
{
    public TKey Id { get; set; } = default;
}