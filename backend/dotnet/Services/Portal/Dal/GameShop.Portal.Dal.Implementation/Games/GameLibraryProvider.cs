using GameShop.Dal.Common.Extensions;
using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GameShop.Portal.Dal.Implementation.Games;


public class GameLibraryProvider : BaseCachedProvider<GameLibrary, int, IPortalDbContext>, IGameLibraryProvider
{
    public GameLibraryProvider(IPortalDbContext dbContext, ICacheProvider cacheProvider) 
        : base(dbContext, cacheProvider)
    {
    }

    public async Task<PaginatedList<GameLibrary>> GetLibraryAsync(GetLibraryDalRequest dalRequest)
    {
        var cacheKey = GetParameterizedCacheKey(dalRequest);
        var cachedValue = await GetCachedValueAsync<PaginatedList<GameLibrary>>(cacheKey);
        
        if (cachedValue is not null)
            return cachedValue;

        var query = Set.AsNoTracking()
                       .Include(gl => gl.Game) 
                       .Where(gl => gl.UserId == dalRequest.UserId);

        if (!string.IsNullOrWhiteSpace(dalRequest.SearchQuery))
        {
            var search = dalRequest.SearchQuery.Trim().ToLower();
            query = query.Where(gl => gl.Game!.Name.ToLower().Contains(search));
        }

        query = query.OrderByDescending(gl => gl.PurchasedDt);

        var totalCount = await query.CountAsync();
        
        var result = await query.UseTakeSkip(dalRequest.Take, dalRequest.Skip)
                                                .ToListAsync();

        var paginatedResult = new PaginatedList<GameLibrary>(result, dalRequest.Take, dalRequest.Skip, totalCount);

        await SetCachedValueAsync(cacheKey, paginatedResult, TimeSpan.FromMinutes(10));
        
        return paginatedResult;
    }

    public async Task<bool> HasGameAsync(Guid userId, int gameId)
    {
        var cacheKey = $"Library:has:{userId}:{gameId}";
        var cachedValue = await GetCachedValueAsync<bool?>(cacheKey);

        if (cachedValue.HasValue)
        {
            return cachedValue.Value;
        }

        var hasGame = await Set.AsNoTracking()
                               .AnyAsync(gl => gl.UserId == userId && gl.GameId == gameId);

        await SetCachedValueAsync(cacheKey, hasGame, TimeSpan.FromMinutes(30));

        return hasGame;
    }

    protected override string GetCacheKey(int key) 
        => $"{nameof(GameLibrary)}:{key}";

    protected override List<string> GetAllCacheKeys(GameLibrary entity)
    {
        return 
        [
            GetCacheKey(entity.Id),
            $"{nameof(GameLibrary)}:has:{entity.UserId}:{entity.GameId}"
        ];
    }

    protected override List<string> GetAllCachePrefixes(GameLibrary entity)
    {
        return [GetLibraryListPrefix(entity.UserId)];
    }

    private static string GetLibraryListPrefix(Guid userId) 
        => $"{nameof(GameLibrary)}:list:{userId}";

    private static string GetParameterizedCacheKey(GetLibraryDalRequest dalRequest)
    {
        var json = JsonSerializer.Serialize(dalRequest);
        return $"{GetLibraryListPrefix(dalRequest.UserId)}:{json}";
    }
}