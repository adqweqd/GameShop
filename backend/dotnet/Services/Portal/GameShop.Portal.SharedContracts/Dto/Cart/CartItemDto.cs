namespace GameShop.Portal.SharedContracts.Dto.Cart;


public record CartItemDto(
    int GameId, 
    string GameName, 
    string? ImageUri, 
    decimal PriceSnapshot, 
    decimal FinalPrice    
);