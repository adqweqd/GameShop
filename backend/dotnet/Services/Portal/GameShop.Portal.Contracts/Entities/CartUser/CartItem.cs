using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Games;

namespace GameShop.Portal.Contracts.Entities.CartUser;

[Table("cart_item", Schema = DatabaseConsts.PortalSchema)]
public class CartItem : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("cart_user_id")]
    public Guid CartUserId { get; init; }

    //навигация
    public Cart? Cart { get; init; }

    [Column("game_id")]
    public int GameId { get; init; }

    //навигация
    public Game? Game { get; init; }

    [Column("price_snapshot")]
    public decimal PriceSnapshot { get; set; }

    [Column("added_dt")]
    public DateTimeOffset AddedDt { get; init; } = DateTimeOffset.UtcNow;
}
