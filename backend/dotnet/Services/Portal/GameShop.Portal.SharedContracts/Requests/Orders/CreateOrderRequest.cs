namespace GameShop.Portal.SharedContracts.Requests.Orders;

public record CreateOrderRequest(
    List<int> GameId
);