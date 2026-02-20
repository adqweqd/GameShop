using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Interfaces.Genre;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.Contracts.Entities.Genres;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Portal.Dal.Implementation.Genres;


public class GenreProvider : BaseCachedProvider<Genre, int, IPortalDbContext>, IGenreProvider
{

    public GenreProvider(IPortalDbContext dbContext, ICacheProvider cacheProvider) 
        : base(dbContext, cacheProvider)
    {
    }
    
    public async Task<IList<Genre>> GetAllAsync()
    {
        var cacheKey = GetAllCacheKey();
        
        var cachedValue = await GetCachedValueAsync<IList<Genre>>(cacheKey);
        if (cachedValue is not null)
        {
            return cachedValue;
        }

        var result = await Set.AsNoTracking()
            .OrderBy(g => g.Name)
            .ToListAsync();

        await SetCachedValueAsync(cacheKey, result, TimeSpan.FromHours(1));
        
        return result;
    }
    protected override string GetCacheKey(int key) 
        => $"{nameof(Genre)}:{key}"; 
    
    private string GetAllCacheKey() => $"{nameof(Genre)}:all";

    protected override List<string> GetAllCacheKeys(Genre entity)
    {
        return 
        [
            GetCacheKey(entity.Id),
            GetAllCacheKey() 
        ];
    }

    protected override List<string> GetAllCachePrefixes(Genre entity)
    {
        return [$"{nameof(Genre)}:"]; 
    }
}
