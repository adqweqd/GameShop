using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Comments;
using GameShop.Portal.SharedContracts.Requests.Comments.Comment;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Dal.Interfaces.Comment;

public interface ICommentProvider : IBaseProvider<Contracts.Entities.Comments.Comment, int, IPortalDbContext>
{
    Task<PaginatedList<Contracts.Entities.Comments.Comment>> GetCommentsAsync(GetCommentsRequest request);
    
    Task AddVoteAsync(CommentVote vote);

    Task RemoveVoteAsync(CommentVote vote);

     Task UpdateCommentStatsAsync(int commentId, int likesDelta, int dislikesDelta);

    Task<CommentVote?> GetVoteAsync(VoteCommentDalRequest dalRequest);
}

 