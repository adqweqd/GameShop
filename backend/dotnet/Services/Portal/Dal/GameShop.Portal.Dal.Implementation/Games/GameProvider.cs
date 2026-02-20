using GameShop.Dal.Common.Extensions;
using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.Portal.SharedContracts.ValueObjects;
using GameShop.SharedContracts.Common;
using GameShop.Portal.Contracts.Entities.Games; 
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Portal.Dal.Implementation.Games;


public class GameProvider : BaseCachedProvider<Contracts.Entities.Games.Game, int, IPortalDbContext>, IGameProvider
{
    public GameProvider(IPortalDbContext dbContext, ICacheProvider cacheProvider) 
        : base(dbContext, cacheProvider)
    {
    }

    public async Task<PaginatedList<Game>> GetGamesAsync(GetGameRequest request
    )
    {
        var cacheKey = GetParameterizedCacheKey(request);
        var cachedValue = await GetCachedValueAsync<PaginatedList<Game>>(cacheKey);
        if (cachedValue is not null) return cachedValue;

        var query = Set.AsNoTracking();

        if (request.OnlyDiscounted == true)
        {
            query = query.Where(g =>
                g.DiscountPercent > 0 &&
                g.DiscountUntil > DateTimeOffset.UtcNow);
        }

        if (request.OnlyInStock == true)
        {
            query = query.Where(g =>
                g.Keys.Any(k => k.Status == GameKeyStatus.Available));
        }
        
        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            
            var searchQuery = request.SearchQuery.Trim();
        
            if (!string.IsNullOrEmpty(searchQuery))
            {
                var escapedQuery = LikeSearchExtension(searchQuery);
                query = query.Where(g => EF.Functions.ILike(g.Name, $"%{escapedQuery}%"));
            }
        }

        
        if (request.GenreId?.Any() == true)
        {
            query = query.Where(g => g.Genres.Any(j => request.GenreId.Contains(j.Id)));
        }

        
        if (request.MinPrice.HasValue)
        {
            query = query.Where(g => g.Price >= request.MinPrice.Value);
        }
        if (request.MaxPrice.HasValue)
        {
            query = query.Where(g => g.Price <= request.MaxPrice.Value);
        }

        
        query = request.SortBy switch
        {
            GameSortBy.ReleaseDate => query.OrderBy(g => g.ReleaseDate, request.SortMode),
            GameSortBy.Price => query.OrderBy(g => g.Price, request.SortMode),
            GameSortBy.Discount => query.OrderBy(g => g.DiscountPercent, request.SortMode),
            GameSortBy.Name => query.OrderBy(g => g.Name, request.SortMode),
            GameSortBy.Rating => query.OrderBy(g => g.RatingAvg, request.SortMode),
            GameSortBy.Popularity => query.OrderBy(g => g.RatingCount, request.SortMode),
            _ => query.OrderByDescending(g => g.ReleaseDate)
        };


        var total = await query.CountAsync();
        var result = await query.UseTakeSkip(request.Take, request.Skip)
            .Include(g => g.Genres) 
            .ToListAsync();

        var paginated = new PaginatedList<Game>(result, request.Take, request.Skip, total);
        await SetCachedValueAsync(cacheKey, paginated, TimeSpan.FromMinutes(10));
        return paginated;
    }
   
   public async Task<Game?> GetDetailsAsync(int id)
   {
       var cacheKey = GetCacheKey(id);
       var cached = await GetCachedValueAsync<Game>(cacheKey);
       if (cached is not null) return cached;
   
       var game = await Set
           .AsNoTracking()
           .Include(g => g.Requirements)
           .Include(g => g.Media)
           .Include(g => g.Genres)
           .Include(g => g.Languages)
           .FirstOrDefaultAsync(g => g.Id == id);
   
       if (game != null)
           await SetCachedValueAsync(cacheKey, game, TimeSpan.FromMinutes(30));
   
       return game;
   }
   
   private static string LikeSearchExtension(string? input)
   {
       if (string.IsNullOrEmpty(input))
           return string.Empty;
    
       return input
           .Replace("\\", @"\\")
           .Replace("%", @"\%")
           .Replace("_", @"\_")
           .Replace("[", @"\[")
           .Replace("]", @"\]");
   }
   
    protected override string GetCacheKey(int key) 
        => $"{nameof(Contracts.Entities.Games.Game)}:{key}";

    protected override List<string> GetAllCacheKeys(Contracts.Entities.Games.Game entity)
    {
        return 
        [
            GetCacheKey(entity.Id),
            $"{GetCacheKey(entity.Id)}:details"
        ];
    }

    protected override List<string> GetAllCachePrefixes(Contracts.Entities.Games.Game entity)
    {
        return 
        [
            $"{nameof(Contracts.Entities.Games.Game)}:list",
            $"{nameof(Contracts.Entities.Games.Game)}:" 
        ];
    }

    private static string GetDefaultCachePrefix() 
        => $"{nameof(Contracts.Entities.Games.Game)}:list";

    private static string GetParameterizedCacheKey(GetGameRequest request)
    {
        var json = JsonSerializer.Serialize(request);
        return $"{GetDefaultCachePrefix()}:{json}";
    }
}