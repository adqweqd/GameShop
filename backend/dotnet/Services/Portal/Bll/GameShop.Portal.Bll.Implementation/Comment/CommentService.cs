using GameShop.Dal.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.SharedContracts.Messages.Comment;
using GameShop.Messages.SharedContracts.ValueOgjects;
using GameShop.Portal.Bll.Interfaces.Comment;
using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Portal.Dal.Interfaces.Comment;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Dto.Comment;
using GameShop.Portal.SharedContracts.Requests.Comments;
using GameShop.Portal.SharedContracts.Requests.Comments.Comment;
using GameShop.SharedContracts.Common;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.WebApi.Common.Exceptions;
using MapsterMapper;
using Minio.Exceptions;

namespace GameShop.Portal.Bll.Implementation.Comment;

public class CommentService : ICommentService
{
    private readonly ICommentProvider _commentProvider;
    private readonly IUnitOfWork<PortalDbContext> _uow; 
    private readonly IUserContext _userContext;
    private readonly IMapper _mapper;
    private readonly IMessageService _messageService;

    public CommentService(
        ICommentProvider commentProvider,
        IUnitOfWork<PortalDbContext> uow,
        IUserContext userContext,
        IMapper mapper,
        IMessageService messageService)
    {
        _commentProvider = commentProvider ?? throw new ArgumentNullException(nameof(commentProvider));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
    }

    
    public async Task<PaginatedList<CommentDto>> GetCommentsAsync(GetCommentsRequest request)
    {
        var paged = await _commentProvider.GetCommentsAsync(request);
        
        return _mapper.Map<PaginatedList<CommentDto>>(paged);
    }
    
    
    public async Task<CommentDto> CreateCommentAsync(CreateCommentRequest request)
    {
        var entity = new Contracts.Entities.Comments.Comment
        {
            GameId = request.GameId,
            UserId = _userContext.UserId,
            Message = request.Message,
            ParentId = request.ParentId, 
            CreatedDt = DateTimeOffset.UtcNow,
            LikesCount = 0,
            DislikesCount = 0
        };
        
        var created = await _commentProvider.CreateAsync(entity);
        
        await PublishMessageAsync(created.Id, created.GameId, EntityActionType.Created);

        return _mapper.Map<CommentDto>(created);
    }
    
    public async Task<CommentDto> UpdateAsync(int id, UpdateCommentRequest request)
    {
        var entity = await _commentProvider.GetAsync(id, EntityTrackingType.NoTracking);
        if (entity is null)
        {
            throw new EntityNotFoundException();
        }
        
        if (entity.UserId != _userContext.UserId)
        {
            throw new AccessDeniedException();
        }

        entity.Message = request.Message;
        entity.IsEdited = true;
        entity.UpdatedDt = DateTimeOffset.UtcNow;
        
        var updated = await _commentProvider.UpdateAsync(entity);

        await PublishMessageAsync(updated.Id, updated.GameId, EntityActionType.Updated);

        return _mapper.Map<CommentDto>(updated);
    }
    
    public async Task VoteAsync(VoteCommentRequest request)
    {
        var userId = _userContext.UserId;
        
        await _uow.ExecuteAsync(async () =>
        {
            var comment = await _commentProvider.GetAsync(request.CommentId, EntityTrackingType.Tracking);
            if (comment is null)
            {
                throw new EntityNotFoundException();
            }
            
            if (comment.UserId == userId)
                throw new InvalidOperationException("Нельзя голосовать за свой комментарий");
            
            var dalRequest = new VoteCommentDalRequest(request.CommentId, userId, request.IsLike);
            
            var existingVote = await _commentProvider.GetVoteAsync(dalRequest);

            int likesDelta = 0;
            int dislikesDelta = 0;

            if (existingVote is null)
            {
                var newVote = new CommentVote
                {
                    CommentId = request.CommentId,
                    UserId = userId,
                    IsLike = request.IsLike
                };
                await _commentProvider.AddVoteAsync(newVote);

                if (request.IsLike) likesDelta = 1;
                else dislikesDelta = 1;
            }
            else
            {
                if (existingVote.IsLike == request.IsLike)
                {
                    await _commentProvider.RemoveVoteAsync(existingVote);

                    if (existingVote.IsLike) likesDelta = -1;
                    else dislikesDelta = -1;
                }
                else
                {
                    await _commentProvider.RemoveVoteAsync(existingVote);
                    
                    var newVote = new CommentVote
                    {
                        CommentId = request.CommentId,
                        UserId = userId,
                        IsLike = request.IsLike
                    };
                    await _commentProvider.AddVoteAsync(newVote);
                    
                    if (request.IsLike)
                    {
                        dislikesDelta = -1;
                        likesDelta = 1;
                    }
                    else
                    {
                        likesDelta = -1;
                        dislikesDelta = 1;
                    }
                }
            }
            
            if (likesDelta != 0 || dislikesDelta != 0)
            {
                await _commentProvider.UpdateCommentStatsAsync(request.CommentId, likesDelta, dislikesDelta);
                
                comment.LikesCount += likesDelta;
                comment.DislikesCount += dislikesDelta;
            }
            
            await PublishStatsAsync(comment.Id, comment.GameId, comment.LikesCount, comment.DislikesCount);
        });
    }
    
    private async Task PublishMessageAsync(int commentId, int gameId, EntityActionType actionType)
    {
        var message = new CommentChangedMessage
        {
            ActionType = actionType, 
            CommentId = commentId,
            GameId = gameId
        };
        await _messageService.Publish(message);
    }

    private async Task PublishStatsAsync(int commentId, int gameId, int likes, int dislikes)
    {
        var message = new CommentStatsChangedMessage
        {
            ActionType = EntityActionType.Updated, 
            CommentId = commentId,
            GameId = gameId,
            LikesCount = likes,
            DislikesCount = dislikes
        };
        await _messageService.Publish(message);
    }
}