using ECommerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configurations;

public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(x => x.Price).HasColumnType("decimal(18,2)");

        builder.OwnsOne(x => x.ItemOrdered, item =>
        {
            item.Property(x => x.ProductName).HasMaxLength(100);
            item.Property(x => x.PictureUrl).HasMaxLength(200);
        });
    }
}
