using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Games;

namespace GameShop.Portal.Contracts.Entities.SystemRequirement;

[Table("system_requirement", Schema = DatabaseConsts.PortalSchema)]
public class SystemRequirements : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("game_id")]
    public int GameId { get; init; }
    
    public Game? Game { get; init; }
    
    [Column("min_os")]
    public string? MinOs { get; set; }
    
    [Column("min_cpu")]
    public string? MinCpu { get; set; }
    
    [Column("min_ram")]
    public string? MinRam { get; set; }
    
    [Column("min_gpu")]
    public string? MinGpu { get; set; }
    
    [Column("min_storage")]
    public string? MinStorage { get; set; }
    
    [Column("rec_os")]
    public string? RecOs { get; set; }
    
    [Column("rec_cpu")]
    public string? RecCpu { get; set; }
    
    [Column("rec_ram")]
    public string? RecRam { get; set; }
    
    [Column("rec_gpu")]
    public string? RecGpu { get; set; }
    
    [Column("rec_storage")]
    public string? RecStorage { get; set; }
}
