using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Users;
namespace GameShop.Portal.Contracts.Entities.Comments;

[Table("comment_vote", Schema = DatabaseConsts.PortalSchema)]
public class CommentVote : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("comment_id")]
    public int CommentId { get; init; }
    
    //навигация
    public Comment? Comment { get; init; }
    
    [Column("user_id")]
    public Guid UserId { get; init; }
    
    //навигация
    public User? User { get; init; } 

    [Column("is_like")]
    public bool IsLike { get; set; } = true;
}
