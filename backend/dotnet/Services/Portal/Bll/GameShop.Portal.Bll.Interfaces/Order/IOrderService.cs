using GameShop.Portal.SharedContracts.Dto.Order;
using GameShop.Portal.SharedContracts.Requests.Orders;
using GameShop.SharedContracts.Common;
using Hangfire;

namespace GameShop.Portal.Bll.Interfaces.Order;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request);

    Task<PaginatedList<OrderDto>> GetUserOrdersAsync(GetOrderListRequest request);

    Task<OrderDto> GetOrderDetailsAsync(int orderId);
    
    Task CancelUnpaidOrderAsync(int orderId);
}