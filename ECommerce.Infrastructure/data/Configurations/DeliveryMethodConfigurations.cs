using ECommerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Configurations;

public class DeliveryMethodConfigurations : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
    {
        builder.Property(x => x.Cost).HasColumnType("decimal(18,2)");
        builder.Property(x => x.ShortName).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(100);
        builder.Property(x => x.DeliveryTime).HasMaxLength(50);
    }
}
