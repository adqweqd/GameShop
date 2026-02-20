using GameShop.Messages.SharedContracts.Attributes;

namespace GameShop.Messages.SharedContracts.Messages.Order;

// Или более конкретно "order-{UserId}"
[MessageTopic("user.order")]
public class OrderChangedMessage : BaseMessage
{
    public int OrderId { get; init; }
    public Guid UserId { get; init; }
    public string Status { get; init; } // Текстовое представление статуса для удобства JS
}