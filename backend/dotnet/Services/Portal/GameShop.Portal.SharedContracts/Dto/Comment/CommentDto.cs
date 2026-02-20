namespace GameShop.Portal.SharedContracts.Dto.Comment;

public record CommentDto(
    int Id,
    int GameId,
    Guid UserId,
    string UserName,
    string? UserAvatarUrl,
    string? Message,
    int LikesCount,
    int DislikesCount,
    bool IsEdited,
    DateTimeOffset CreatedDt,
    DateTimeOffset? UpdatedDt,
    int RepliesCount 
);