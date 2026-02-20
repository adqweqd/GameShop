using GameShop.Contracts.Common.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Games;
namespace GameShop.Portal.Contracts.Entities.Genres;

[Table("genre", Schema = DatabaseConsts.PortalSchema)]
public class Genre: IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }
    
    [Column("name")]
    public required string Name { get; set; }
    
    public IList<Game> Games { get; init; } = new List<Game>();
    
}