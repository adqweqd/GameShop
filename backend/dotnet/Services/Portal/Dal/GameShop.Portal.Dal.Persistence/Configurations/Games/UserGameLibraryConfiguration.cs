using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Games;

public class UserGameLibraryConfiguration : IEntityTypeConfiguration<GameLibrary>
{
    public void Configure(EntityTypeBuilder<GameLibrary> builder)
    {
        // UserGameLibrary -> User (N:1)
        builder
            .HasOne(ul => ul.User)
            .WithMany()
            .HasForeignKey(ul => ul.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // UserGameLibrary -> Game (N:1)
        builder
            .HasOne(ul => ul.Game)
            .WithMany(g => g.UserGameLibraries) 
            .HasForeignKey(ul => ul.GameId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}