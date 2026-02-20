using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Dal.Common.Consts;
using GameShop.Contracts.Common.Interfaces;
using  GameShop.Portal.SharedContracts.ValueObjects;


namespace GameShop.Portal.Contracts.Entities.Games;

[Table("game_media", Schema = DatabaseConsts.PortalSchema)]
public class GameMedia : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("game_id")]
    public int GameId { get; init; }
    
    //внешний
    public Game? Game { get; init; } 

    [Column("url")]
    public required string Url { get; set; }

    [Column("type")]
    public MediaType Type { get; set; }
}
