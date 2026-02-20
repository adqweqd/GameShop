using GameShop.Messages.SharedContracts.Attributes;

namespace GameShop.Messages.SharedContracts.Messages.Comment;

[MessageTopic("portal.comments.stats")]
public class CommentStatsChangedMessage : BaseMessage
{
    public int CommentId { get; init; }
    public int GameId { get; init; }
    public int LikesCount { get; init; }
    public int DislikesCount { get; init; }
}