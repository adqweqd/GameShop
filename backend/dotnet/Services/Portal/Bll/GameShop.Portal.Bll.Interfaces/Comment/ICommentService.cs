using GameShop.Portal.SharedContracts.Dto.Comment;
using GameShop.Portal.SharedContracts.Requests.Comments;
using GameShop.Portal.SharedContracts.Requests.Comments.Comment;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Bll.Interfaces.Comment;



public interface ICommentService
{
    Task<PaginatedList<CommentDto>> GetCommentsAsync(GetCommentsRequest request);
    
    Task<CommentDto> CreateCommentAsync(CreateCommentRequest request);
    
    Task VoteAsync(VoteCommentRequest request);

    Task<CommentDto> UpdateAsync(int id, UpdateCommentRequest request);
}