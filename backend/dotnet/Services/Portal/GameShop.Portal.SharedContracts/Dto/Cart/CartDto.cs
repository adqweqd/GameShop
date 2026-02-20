namespace GameShop.Portal.SharedContracts.Dto.Cart;


public record CartDto(
    Guid UserId, 
    decimal TotalPrice, 
    int TotalItems, 
    List<CartItemDto> Items
);