using GameShop.Dal.Common.ValueObjects;
using GameShop.Portal.SharedContracts.ValueObjects.Comments;

namespace GameShop.Portal.SharedContracts.Requests.Comments.Comment;

public record GetCommentsRequest(
    int GameId, 
    int? ParentId,
    CommentSortBy SortBy,    
    OrderByMode SortMode,
    int? Take,
    int? Skip
);