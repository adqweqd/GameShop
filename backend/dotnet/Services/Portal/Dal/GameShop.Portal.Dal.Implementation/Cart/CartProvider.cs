using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Interfaces.Cart;
using Microsoft.EntityFrameworkCore;
using GameShop.Portal.Contracts.Entities.CartUser; 
using GameShop.Portal.Dal.Persistence;

namespace GameShop.Portal.Dal.Implementation.Cart;

public class CartProvider : BaseCachedProvider<Contracts.Entities.CartUser.Cart, Guid, IPortalDbContext>, ICartProvider
{
    public CartProvider(IPortalDbContext dbContext, ICacheProvider cacheProvider) 
        : base(dbContext, cacheProvider)
    {
    }
    
    public async Task AddToCartAsync(CartItem item)
    {
        await DbContext.Set<CartItem>().AddAsync(item);

        await RemoveCacheAsync(item.CartUserId);
    }

    public async Task<Contracts.Entities.CartUser.Cart?> GetCartAsync(Guid userId)
    {
        var cacheKey = GetCacheKey(userId);
        var cached = await GetCachedValueAsync<Contracts.Entities.CartUser.Cart>(cacheKey);
        if (cached != null) return cached;

        var cart = await Set
            .AsNoTracking()
            .Include(c => c.Items)
            .ThenInclude(i => i.Game)
            .FirstOrDefaultAsync(c => c.Id == userId);

        if (cart != null)
            await SetCachedValueAsync(cacheKey, cart, TimeSpan.FromMinutes(30));

        return cart;
    }
    
    public async Task RemoveItemAsync(Guid userId, int gameId)
    {
        var item = await DbContext.Set<CartItem>()
           .FirstOrDefaultAsync(i =>
               i.CartUserId == userId &&
               i.GameId == gameId);

        if (item is not null)
        {
            DbContext.Set<CartItem>().Remove(item);
            await RemoveCacheAsync(userId);
        }
        
    }

    public async Task ClearCartAsync(Guid userId)
    {
        await DbContext.Set<CartItem>()
                       .Where(i => i.CartUserId == userId)
                       .ExecuteDeleteAsync();

        await RemoveCacheAsync(userId);
    }
    
    protected override string GetCacheKey(Guid key) 
        => $"{nameof(Contracts.Entities.CartUser.Cart)}:{key}";

    protected override List<string> GetAllCacheKeys(Contracts.Entities.CartUser.Cart entity) 
        => [GetCacheKey(entity.Id)];

    protected override List<string> GetAllCachePrefixes(Contracts.Entities.CartUser.Cart entity) 
        => [$"{nameof(Contracts.Entities.CartUser.Cart)}:"]; 
    
}

   