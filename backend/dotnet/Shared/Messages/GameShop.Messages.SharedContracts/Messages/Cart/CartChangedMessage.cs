using GameShop.Messages.SharedContracts.Attributes;

namespace GameShop.Messages.SharedContracts.Messages.Cart;

[MessageTopic("portal.cart.changed")]
public class CartChangedMessage : BaseMessage
{
    public required Guid UserId { get; init; }
    
    // Можно добавить кол-во товаров, чтобы фронту не пересчитывать, 
    // но обычно достаточно факта изменения, чтобы фронт перезапросил актуальное состояние.
    public int? TotalItems { get; init; } 
}