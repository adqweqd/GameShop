using GameShop.Portal.Contracts.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Orders;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        // OrderItem -> GameKey (1:1)
        builder
            .HasOne(oi => oi.GameKey)
            .WithMany()
            .HasForeignKey(oi => oi.GameKeyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
