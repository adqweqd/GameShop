using GameShop.Portal.Contracts.Entities.Orders;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Orders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // Order -> User (N:1)
        builder
            .HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> OrderItem (1:N)
        builder
            .HasMany(o => o.Items)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Enum для статуса заказа
        builder.Property(o => o.Status)
            .HasConversion<string>();
        
        // Индекс для поиска заказов пользователя
        builder.HasIndex(o => new { o.UserId, o.CreatedDt });

    }
    
}