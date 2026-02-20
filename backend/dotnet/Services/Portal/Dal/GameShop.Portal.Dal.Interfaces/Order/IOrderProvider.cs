using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Orders;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Dal.Interfaces.Order;

public interface IOrderProvider : IBaseProvider<Contracts.Entities.Orders.Order, int, IPortalDbContext>
{
    Task<PaginatedList<Contracts.Entities.Orders.Order>> GetUserOrdersAsync(GetOrderListRequest request);

    Task<Contracts.Entities.Orders.Order?> GetOrderDetailsAsync(int orderId, Guid userId);
}


