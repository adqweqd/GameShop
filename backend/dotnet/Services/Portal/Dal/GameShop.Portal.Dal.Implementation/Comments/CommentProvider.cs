using GameShop.Dal.Common.Extensions;
using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Interfaces.Comment;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Comments.Comment;
using GameShop.Portal.SharedContracts.ValueObjects.Comments;
using GameShop.SharedContracts.Common;
using GameShop.Portal.Contracts.Entities.Comments; 
using System.Text.Json;
using GameShop.Portal.SharedContracts.Requests.Comments;

namespace GameShop.Portal.Dal.Implementation.Comments;

using Microsoft.EntityFrameworkCore;

public class CommentProvider : BaseCachedProvider<Comment, int, IPortalDbContext>, ICommentProvider
{
    public CommentProvider(IPortalDbContext dbContext, ICacheProvider cacheProvider) 
        : base(dbContext, cacheProvider)
    {
    }

    public async Task<PaginatedList<Comment>> GetCommentsAsync(GetCommentsRequest request)
    {
        var cacheKey = GetParameterizedCacheKey(request);
        var cachedValue = await GetCachedValueAsync<PaginatedList<Comment>>(cacheKey);
        if (cachedValue is not null) return cachedValue;

        IQueryable<Comment> query = Set.AsNoTracking()
            .Where(c => c.GameId == request.GameId)
            .Where(c => c.ParentId == request.ParentId)
            .Include(c => c.User); 

        
        query = request.SortBy switch
        {
            CommentSortBy.CreatedDt => query.OrderBy(c => c.CreatedDt, request.SortMode),
            CommentSortBy.Rating => query.OrderBy(c => c.LikesCount - c.DislikesCount, request.SortMode),
            _ => query.OrderByDescending(c => c.CreatedDt)
        };

        var total = await query.CountAsync();
        var result = await query.UseTakeSkip(request.Take, request.Skip).ToListAsync();
        var paginated = new PaginatedList<Comment>(result, request.Take, request.Skip, total);
        
        await SetCachedValueAsync(cacheKey, paginated, TimeSpan.FromMinutes(2));
        return paginated;
    }
    
    
    public async Task<CommentVote?> GetVoteAsync(VoteCommentDalRequest dalRequest)
    {
        return await DbContext.Set<CommentVote>()
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.CommentId == dalRequest.CommentId && v.UserId == dalRequest.UserId);
    }
    
    public async Task UpdateCommentStatsAsync(
        int commentId,
        int likesDelta,
        int dislikesDelta)
    {
        await Set
            .Where(c => c.Id == commentId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.LikesCount, c => c.LikesCount + likesDelta)
                .SetProperty(c => c.DislikesCount, c => c.DislikesCount + dislikesDelta));

        await RemoveCacheAsync(commentId);
    }
    
    public async Task AddVoteAsync(CommentVote vote)
    {
        await DbContext.Set<CommentVote>().AddAsync(vote);
    }

    public Task RemoveVoteAsync(CommentVote vote)
    {
        DbContext.Set<CommentVote>().Remove(vote);
        return Task.CompletedTask;  
    }

    protected override string GetCacheKey(int key)
        => $"{nameof(Comment)}:{key}";

    protected override List<string> GetAllCacheKeys(Comment entity)
    {
        return [GetCacheKey(entity.Id)];
    }

    protected override List<string> GetAllCachePrefixes(Comment entity)
    {
        
        return [$"{nameof(Comment)}:list:{entity.GameId}"];
    }

    private static string GetListCachePrefix(int gameId)
        => $"{nameof(Comment)}:list:{gameId}";

    private static string GetParameterizedCacheKey(GetCommentsRequest request)
    {
        var json = JsonSerializer.Serialize(request);
        return $"{GetListCachePrefix(request.GameId)}:{json}";
    }
}