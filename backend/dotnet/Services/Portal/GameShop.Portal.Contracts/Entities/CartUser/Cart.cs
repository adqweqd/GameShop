using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Users;

namespace GameShop.Portal.Contracts.Entities.CartUser;
[Table("cart", Schema = DatabaseConsts.PortalSchema)]
public class Cart : IEntity<Guid>
{
    [Key]
    [Column("user_id")]
    public Guid Id { get; init; }   

    public User? User { get; init; } 

    public IList<CartItem> Items { get; init; } = new List<CartItem>();
}
