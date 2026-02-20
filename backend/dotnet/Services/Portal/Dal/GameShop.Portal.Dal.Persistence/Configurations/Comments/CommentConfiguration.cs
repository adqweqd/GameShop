using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Comments;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        // Comment -> User (N:1)
        builder
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Comment -> CommentVote (1:N)
        builder
            .HasMany(c => c.Votes)
            .WithOne(cv => cv.Comment)
            .HasForeignKey(cv => cv.CommentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Индексы для сортировки комментариев
        builder.HasIndex(c => new { c.GameId, c.CreatedDt })
               .HasFilter("is_deleted = false");
        builder.HasIndex(c => new { c.GameId, c.LikesCount })
               .HasFilter("is_deleted = false");
    }
}