namespace GameShop.Portal.SharedContracts.Requests.Comments.Comment;


public record CreateCommentRequest(
    int GameId,
    string? Message,
    int? ParentId 
);