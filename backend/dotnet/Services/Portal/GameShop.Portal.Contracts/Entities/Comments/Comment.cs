using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Users.Contracts.Entities.Users;

namespace GameShop.Portal.Contracts.Entities.Comments;
[Table("comment", Schema = DatabaseConsts.PortalSchema)]
public class Comment : ISoftDelete, IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("game_id")]
    public int GameId { get; init; }
    
    [Column("parent_id")]
    public int? ParentId { get; set; }
    
    public Comment? Parent { get; set; }
    
    //навигация
    public Game? Game { get; init; }

    [Column("user_id")]
    public Guid UserId { get; init; }
    
    //навигация
    public User? User { get; init; }
    
    //soft delete
    [Column("is_deleted")]
    public bool IsDeleted { get; set; } 
    
    //soft delete
    [Column("deleted_dt")]
    public DateTimeOffset? DeletedDt { get; set; }   
    
    //soft delete
    [Column("deleted_reason")]
    public string? DeletedReason { get; set; } 

    [Column("message")]
    public string? Message { get; set; }

    [Column("is_edited")]
    public bool IsEdited { get; set; } = false;

    [Column("created_dt")]
    public DateTimeOffset CreatedDt { get; init; } = DateTimeOffset.UtcNow;

    [Column("updated_dt")]
    public DateTimeOffset? UpdatedDt { get; set; }

    [Column("likes_count")]
    public int LikesCount { get; set; }

    [Column("dislikes_count")]
    public int DislikesCount { get; set; }

    // навигации
    public IList<CommentVote> Votes { get; set; } =  new List<CommentVote>();
}
