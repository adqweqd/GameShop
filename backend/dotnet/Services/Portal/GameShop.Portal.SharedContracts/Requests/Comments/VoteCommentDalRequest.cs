namespace GameShop.Portal.SharedContracts.Requests.Comments;

/// <summary>
/// Лайк/Дизлайк отзыва.
/// </summary>
public record VoteCommentDalRequest(
    int CommentId,
    Guid UserId,
    bool IsLike
);  