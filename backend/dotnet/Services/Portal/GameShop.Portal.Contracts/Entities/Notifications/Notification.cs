using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Users;
namespace GameShop.Portal.Contracts.Entities.Notifications;

[Table("notification", Schema = DatabaseConsts.PortalSchema)]
public class Notification : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("user_id")]
    public Guid UserId { get; init; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; init; } 

    [Column("title")]
    public required string Title { get; set; }

    [Column("message")]
    public required string Message { get; set; }
    
    //json для фронта
    [Column("payload")]
    public string? Payload { get; set; }  

    [Column("is_read")]
    public bool IsRead { get; set; } = false;

    [Column("created_dt")]
    public DateTimeOffset CreatedDt { get; init; } = DateTimeOffset.UtcNow;
}
