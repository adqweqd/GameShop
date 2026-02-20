using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GameShop.Users.Contracts.Entities.Users;
namespace GameShop.Users.Dal.Persistence.Configurations.Users;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // User -> Transaction (1:N)
        builder
            .HasMany(u => u.Transactions)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasIndex(u => u.SteamId)
            .IsUnique();
        
        // Enum для роли
        builder.Property(u => u.Role)
            .HasConversion<string>();
    }
}