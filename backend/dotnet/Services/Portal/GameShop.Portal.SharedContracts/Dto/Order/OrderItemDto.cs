namespace GameShop.Portal.SharedContracts.Dto.Order;


public record OrderItemDto(
    int Id,
    int GameId,
    string GameName,
    string? GameImageUri,
    decimal PriceAtPurchase, 
    int? GameKeyId,
    string? KeyValue 
);