using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.CartUser;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Genres;
using GameShop.Portal.Contracts.Entities.SystemRequirement;

namespace GameShop.Portal.Dal.Persistence.Configurations.Games;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder
            .HasMany(g => g.Genres)
            .WithMany(g => g.Games)
            .UsingEntity(j => j.ToTable("game_genres", DatabaseConsts.PortalSchema));
            
        // Game -> GameMedia (1:N) 
        builder
            .HasMany(g => g.Media)
            .WithOne(m => m.Game)
            .HasForeignKey(m => m.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // Game -> GameLocalization (1:N) 
        builder
            .HasMany(g => g.Languages)
            .WithOne(l => l.Game)
            .HasForeignKey(l => l.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        // Game -> SystemRequirement (1:1) 
        builder
            .HasOne(g => g.Requirements)
            .WithOne(sr => sr.Game)
            .HasForeignKey<SystemRequirements>(sr => sr.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Game -> GameKey (1:N)
        builder
            .HasMany(g => g.Keys)
            .WithOne(k => k.Game)
            .HasForeignKey(k => k.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        // Game -> OrderItem (1:N)
        builder
            .HasMany(g => g.OrderItems)
            .WithOne(oi => oi.Game)
            .HasForeignKey(oi => oi.GameId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Game -> Comment (1:N)
        builder
            .HasMany(g => g.Comments)
            .WithOne(c => c.Game)
            .HasForeignKey(c => c.GameId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Game -> CartItem (1:N)
        builder
            .HasMany(g => g.CartItems)
            .WithOne(ci => ci.Game)
            .HasForeignKey(ci => ci.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(g => g.Name)
               .HasFilter("is_deleted = false");
        
        builder.HasIndex(g => g.Price)
               .HasFilter("is_deleted = false");

        builder.HasIndex(g => g.ReleaseDate)
               .HasFilter("is_deleted = false");

        builder.HasIndex(g => g.DiscountPercent)
               .HasFilter("is_deleted = false");

        builder.HasIndex(g => g.RatingAvg)
               .HasFilter("is_deleted = false");
        
        builder.HasIndex(g => g.RatingCount)
               .HasFilter("is_deleted = false");
    }
}
