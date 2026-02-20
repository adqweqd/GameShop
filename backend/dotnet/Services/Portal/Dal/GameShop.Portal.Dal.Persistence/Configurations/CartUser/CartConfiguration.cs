using GameShop.Portal.Contracts.Entities.CartUser;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.CartUser;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        // Cart -> User (1:1)
        builder.HasOne(c => c.User)
            .WithOne()
            .HasForeignKey<Cart>(c => c.Id)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Cart -> CartItem (1:N)
        builder
            .HasMany(c => c.Items)
            .WithOne(ci => ci.Cart)
            .HasForeignKey(ci => ci.CartUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}