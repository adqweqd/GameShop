using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Games;

namespace GameShop.Portal.Contracts.Entities.Orders;

[Table("order_item", Schema = DatabaseConsts.PortalSchema)]
public class OrderItem : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("order_id")]
    public int OrderId { get; set; }

    //внешний
    public Order? Order { get; init; } 

    [Column("game_id")]
    public int GameId { get; init; }

    //внешний
    public Game? Game { get; init; } 

    /// <summary>Цена покупки (фиксированная на момент оплаты).</summary>
    [Column("price_at_purchase")]
    public decimal PriceAtPurchase { get; set; }

    /// <summary>Если выдавался ключ — ссылка на ключ.</summary>
    [Column("game_key_id")]
    public int? GameKeyId { get; init; }

    //внешний
    public GameKey? GameKey { get; init; }
}
