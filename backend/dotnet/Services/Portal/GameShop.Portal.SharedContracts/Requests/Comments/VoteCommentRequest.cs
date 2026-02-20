namespace GameShop.Portal.SharedContracts.Requests.Comments;

public record VoteCommentRequest(
    int CommentId,
    bool IsLike
);  