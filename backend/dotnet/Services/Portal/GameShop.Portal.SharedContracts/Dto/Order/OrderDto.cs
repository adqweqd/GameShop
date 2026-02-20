using GameShop.Portal.SharedContracts.ValueObjects;

namespace GameShop.Portal.SharedContracts.Dto.Order;

public record OrderDto(
    int Id,
    Guid UserId,
    decimal TotalPrice,
    OrderStatus Status,
    DateTimeOffset CreatedDt,
    List<OrderItemDto> Items
);