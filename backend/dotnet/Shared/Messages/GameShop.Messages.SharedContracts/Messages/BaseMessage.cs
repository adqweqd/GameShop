using GameShop.Messages.SharedContracts.ValueOgjects;

namespace GameShop.Messages.SharedContracts.Messages;

public abstract class BaseMessage
{
    public required EntityActionType ActionType { get; init; }
    
    public object? Payload { get; init; }
}