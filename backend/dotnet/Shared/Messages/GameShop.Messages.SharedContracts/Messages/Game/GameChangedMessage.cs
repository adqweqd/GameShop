using GameShop.Messages.SharedContracts.Attributes;

namespace GameShop.Messages.SharedContracts.Messages.Game;

/// <summary>
/// Сообщение об изменении игры (для обновления витрины в реальном времени).
/// </summary>
[MessageTopic("store.game.changed")]
public class GameChangedMessage : BaseMessage
{
    public required int GameId { get; init; }
    public decimal? NewPrice { get; init; }
}