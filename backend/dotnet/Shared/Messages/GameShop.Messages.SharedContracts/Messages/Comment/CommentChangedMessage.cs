using GameShop.Messages.SharedContracts.ValueOgjects;

namespace GameShop.Messages.SharedContracts.Messages.Comment;

public class CommentChangedMessage : BaseMessage
{
    public int CommentId { get; init; }
    public int GameId { get; init; }
}