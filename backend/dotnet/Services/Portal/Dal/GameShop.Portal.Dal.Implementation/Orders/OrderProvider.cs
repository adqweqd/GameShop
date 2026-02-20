using GameShop.Dal.Common.Extensions;
using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Interfaces.Order;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Orders;
using GameShop.SharedContracts.Common;
using System.Text.Json;
using GameShop.Portal.Contracts.Entities.Orders;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Portal.Dal.Implementation.Orders;



public class OrderProvider : BaseCachedProvider<Order, int, IPortalDbContext>, IOrderProvider
{

    public OrderProvider(IPortalDbContext dbContext, ICacheProvider cacheProvider) :
        base(dbContext, cacheProvider)
    {
    }

    public async Task<PaginatedList<Order>> GetUserOrdersAsync(GetOrderListRequest request)
    {
        var cacheKey = GetParameterizedCacheKey(request);
        var cachedValue = await GetCachedValueAsync<PaginatedList<Order>>(cacheKey);
        if (cachedValue is not null) return cachedValue;

        var query = Set.AsNoTracking().Where(o => o.UserId == request.UserId);

        if (request.Status.HasValue)
        {
            query = query.Where(o => o.Status == request.Status.Value);
        }
        
        query = query.OrderByDescending(o => o.CreatedDt);

        var total = await query.CountAsync();
        var result = await query.UseTakeSkip(request.Take, request.Skip)
                                .Include(o => o.Items).ThenInclude(oi => oi.Game)
                                .ToListAsync();

        var paginated = new PaginatedList<Order>(result, request.Take, request.Skip, total);
        
        await SetCachedValueAsync(cacheKey, paginated, TimeSpan.FromMinutes(5));
        return paginated;
    }

    public async Task<Order?> GetOrderDetailsAsync(int orderId, Guid userId)
    {
        var cacheKey = $"{GetCacheKey(orderId)}:details";
        var cachedValue = await GetCachedValueAsync<Order>(cacheKey);
        if (cachedValue is not null) return cachedValue;
        
        var order = await Set.AsNoTracking()
            .Include(o => o.Items).ThenInclude(oi => oi.Game)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
            
        if (order is not null) await SetCachedValueAsync(cacheKey, order, TimeSpan.FromMinutes(10));
        return order;
    }
    
    protected override string GetCacheKey(int key)
    {
        return $"{nameof(Order)}:{key}";
    }

    private static string GetListCachePrefix(Guid userId)
    {
        return $"{nameof(Order)}:list:user:{userId}";
    }

    private static string GetParameterizedCacheKey(GetOrderListRequest request)
    {
        var json = JsonSerializer.Serialize(request);
        return $"{GetListCachePrefix(request.UserId)}:{json}"; 
    }

    protected override List<string> GetAllCacheKeys(Order entity)
    {
        return [GetCacheKey(entity.Id),
            $"{GetCacheKey(entity.Id)}:details"];
    }
    
    protected override List<string> GetAllCachePrefixes(Order entity)
    {
        return [GetListCachePrefix(entity.UserId)];
    }
}

