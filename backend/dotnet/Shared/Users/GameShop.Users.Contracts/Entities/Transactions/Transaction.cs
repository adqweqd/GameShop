using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Contracts.ValueObjects;

namespace GameShop.Users.Contracts.Entities.Transactions;

[Table("transaction", Schema = DatabaseConsts.UserSchema)]
public class Transaction : IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; private set; }

    /// <summary>Пользователь, который совершил платёж/возврат.</summary>
    [Column("user_id")]
    public Guid? UserId { get; init; }
    //навигация
    public User? User { get; init; } 

    /// <summary>Тип транзакции (ExternalPayment, Refund).</summary>
    [Column("type")]
    public TransactionType Type { get; set; }

    /// <summary>Сумма (положительная = входящий платёж, отрицательная = списание/возврат).</summary>
    [Column("amount")]
    public decimal Amount { get; set; }

    /// <summary>Внешний идентификатор платёжного провайдера (webhook id).</summary>
    [Column("external_payment_id")]
    public string? ExternalPaymentId { get; set; }

    /// <summary>Если связано — OrderId.</summary>
    [Column("order_id")]
    public int? OrderId { get; set; }

    /// <summary>Дата создания.</summary>
    [Column("created_dt")]
    public DateTimeOffset CreatedDt { get; private set; } = DateTimeOffset.UtcNow;
}
