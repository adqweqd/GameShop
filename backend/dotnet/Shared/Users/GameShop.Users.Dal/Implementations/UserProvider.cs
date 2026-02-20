using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Dal.Interfaces;
using GameShop.Users.Dal.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Users.Dal.Implementations;
public class UserProvider : BaseCachedProvider<User, Guid, IUserDbContext>, IUserProvider
{
    public UserProvider(IUserDbContext dbContext, ICacheProvider cacheProvider) 
        : base(dbContext, cacheProvider) { }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await GetAsync(id, EntityTrackingType.NoTracking);
    }

    public async Task<User?> GetBySteamIdAsync(string steamId)
    {
        return await Set.AsNoTracking().FirstOrDefaultAsync(u => u.SteamId == steamId);
    }

    public async Task<User?> GetBySteamIdWithDeletedAsync(string steamId)
    {
        return await Set.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(u => u.SteamId == steamId);
    }

    public async Task<User?> GetCachedUserBySteamIdAsync(string steamId)
    {
        var mappingKey = $"steam_map:{steamId}";

        var cachedUserId = await GetCachedValueAsync<Guid?>(mappingKey);

        if (cachedUserId.HasValue)
        {
            return await GetAsync(cachedUserId.Value, EntityTrackingType.NoTracking);
        }

        var user = await GetBySteamIdWithDeletedAsync(steamId);

        if (user != null)
        {
            await SetCachedValueAsync(mappingKey, user.Id, TimeSpan.FromHours(1));
        }

        return user;
    }


    protected override string GetCacheKey(Guid key) => $"user:{key}";

    protected override List<string> GetAllCacheKeys(User entity)
    {
        return 
        [
            GetCacheKey(entity.Id),
            $"steam_map:{entity.SteamId}" 
        ];
    }

    protected override List<string> GetAllCachePrefixes(User entity) => [];
}