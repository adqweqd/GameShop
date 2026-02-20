using GameShop.Portal.Contracts.Entities.Notifications;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Notifications;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        // Notification -> User (N:1)
        builder
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Индекс для непрочитанных уведомлений
        builder.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedDt });
    }
}
