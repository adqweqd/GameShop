using GameShop.Portal.SharedContracts.Dto.Cart;

namespace GameShop.Portal.Bll.Interfaces.Cart;

public interface ICartService
{
    /// <summary>
    /// Получает текущую корзину пользователя.
    /// </summary>
    Task<CartDto> GetUserCartAsync();
    
    /// <summary>
    /// Добавляет товар в корзину.
    /// </summary>
    Task AddToCartAsync(int gameId);
    
    /// <summary>
    /// Удаляет товар из корзины.
    /// </summary>
    Task RemoveItemAsync(int gameId);
    
    /// <summary>
    /// Полная очистка корзины.
    /// </summary>
    Task ClearCartAsync();
}