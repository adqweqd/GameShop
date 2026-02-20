using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Portal.SharedContracts.ValueObjects;
namespace GameShop.Portal.Contracts.Entities.Orders;

[Table("order", Schema = DatabaseConsts.PortalSchema)]
public class Order : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("user_id")]
    public Guid UserId { get; init; }

    //внешний
    public User? User { get; init; }

    [Column("total_price")]
    public decimal TotalPrice { get; set; }

    [Column("status")]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Column("created_dt")]
    public DateTimeOffset CreatedDt { get; init; } = DateTimeOffset.UtcNow;

    public IList<OrderItem> Items { get; init; }
}
