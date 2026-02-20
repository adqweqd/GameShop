using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Contracts.Entities.CartUser;
using GameShop.Portal.Dal.Persistence;

namespace GameShop.Portal.Dal.Interfaces.Cart;

public interface ICartProvider : IBaseProvider<Contracts.Entities.CartUser.Cart, Guid, IPortalDbContext>
{
    Task<Contracts.Entities.CartUser.Cart?> GetCartAsync(Guid userId);
    
    Task AddToCartAsync(CartItem item);

    Task RemoveItemAsync(Guid userId, int gameId);
    
    Task ClearCartAsync(Guid userId);
}