using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Users;

namespace GameShop.Portal.Contracts.Entities.Games;

[Table("user_game_library", Schema = DatabaseConsts.PortalSchema)]
public class GameLibrary : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("user_id")]
    public Guid UserId { get; init; }
    //навигация
    public User? User { get; init; } 

    [Column("game_id")]
    public int GameId { get; init; }

    //навигация
    public Game? Game { get; init; }
    
    [Column("purchased_dt")]
    public DateTimeOffset PurchasedDt { get; init; } = DateTimeOffset.UtcNow;
}
