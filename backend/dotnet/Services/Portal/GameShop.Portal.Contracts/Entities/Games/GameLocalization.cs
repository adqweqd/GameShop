using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;

namespace GameShop.Portal.Contracts.Entities.Games;

[Table("game_localization", Schema = DatabaseConsts.PortalSchema)]
public class GameLocalization : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }
    
    //внешний
    public Game? Game { get; init; }
    
    [Column("game_id")]
    public int GameId { get; init; }
    
    [Column("language_name")]
    public required string LanguageName { get; set; }

    [Column("ui")]
    public bool Ui { get; set; }
    
    [Column("audio")]
    public bool Audio { get; set; }
    
    [Column("subtitles")]
    public bool Subtitles { get; set; }
    
}
