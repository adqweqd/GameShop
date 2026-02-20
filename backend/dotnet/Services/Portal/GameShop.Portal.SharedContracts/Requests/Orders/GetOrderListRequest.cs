using GameShop.Portal.SharedContracts.ValueObjects;

namespace GameShop.Portal.SharedContracts.Requests.Orders;

public record GetOrderListRequest(
    Guid UserId,
    OrderStatus? Status, 
    int? Take,
    int? Skip
);