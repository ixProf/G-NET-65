using ECommerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configurations;

public class OrderConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(x => x.SubTotal).HasColumnType("decimal(18,2)");

        builder.OwnsOne(x => x.ShipToAddress, address =>
        {
            address.Property(x => x.FirstName).HasMaxLength(50);
            address.Property(x => x.LastName).HasMaxLength(50);
            address.Property(x => x.Street).HasMaxLength(50);
            address.Property(x => x.City).HasMaxLength(50);
            address.Property(x => x.Country).HasMaxLength(50);
        });

        builder.HasOne(x => x.DeliveryMethod)
            .WithMany()
            .HasForeignKey(x => x.DeliveryMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Items)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
