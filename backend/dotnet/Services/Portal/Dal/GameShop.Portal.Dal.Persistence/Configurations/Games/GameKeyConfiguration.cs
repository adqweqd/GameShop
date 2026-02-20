using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Games;

public class GameKeyConfiguration : IEntityTypeConfiguration<GameKey>
{
    public void Configure(EntityTypeBuilder<GameKey> builder)
    {
        // GameKey -> User (N:1)
        builder
            .HasOne(k => k.User)
            .WithMany()
            .HasForeignKey(k => k.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Enum для статуса ключа
        builder.Property(k => k.Status)
               .HasConversion<string>();
        
    }
}