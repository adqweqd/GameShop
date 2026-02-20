using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Users.Contracts.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Comments;

public class CommentVoteConfiguration : IEntityTypeConfiguration<CommentVote>
{
    public void Configure(EntityTypeBuilder<CommentVote> builder)
    {
        // CommentVote -> User (N:1)
        builder
            .HasOne(cv => cv.User)
            .WithMany()
            .HasForeignKey(cv => cv.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Уникальный индекс: пользователь не может голосовать дважды за комментарий
        builder.HasIndex(cv => new { cv.CommentId, cv.UserId });

    }
}