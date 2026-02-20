using GameShop.Portal.Contracts.Entities.CartUser;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.CartUser;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        // Уникальный индекс: одна игра не может быть дважды в корзине
        builder.HasIndex(ci => new { ci.CartUserId, ci.GameId })
               .IsUnique();
    }
}