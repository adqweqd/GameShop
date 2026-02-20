using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.SharedContracts.ValueObjects;
using GameShop.Users.Contracts.Entities.Users;


namespace GameShop.Portal.Contracts.Entities.Games;

[Table("game_key", Schema = DatabaseConsts.PortalSchema)]
public class GameKey : ISoftDelete, IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }

    [Column("game_id")]
    public int GameId { get; init; }

    //внешний
    public Game? Game { get; init; }

    [Column("user_id")]
    public Guid? UserId { get; private set; }

    //внешний
    public User? User { get; init; }
    
    //soft delete
    [Column("is_deleted")]
    public bool IsDeleted { get; set; } 
    
    //soft delete
    [Column("deleted_dt")]
    public DateTimeOffset? DeletedDt { get; set; }   
    
    //soft delete
    [Column("deleted_reason")]
    public string? DeletedReason { get; set; } 
    
    [Column("key_value")]
    public required string KeyValue { get; set; }
    
    [Timestamp] 
    public uint Version { get; set; }

    [Column("status")]
    public GameKeyStatus Status { get; private set; } = GameKeyStatus.Available;
    
    [Column("assigned_dt")]
    public DateTimeOffset? AssignedDt { get; private set; }
    
    
    public void Reserve(Guid userId)
    {
        if (Status != GameKeyStatus.Available)
        {
            throw new InvalidOperationException($"Нельзя зарезервировать ключ. Текущий статус: {Status}");
        }

        UserId = userId;
        Status = GameKeyStatus.Reserved;
        AssignedDt = DateTimeOffset.UtcNow;
    }
    
    /// <summary>
    /// Освобождает ключ (например, при отмене заказа).
    /// </summary>
    public void Release()
    {
        Status = GameKeyStatus.Available;
        UserId = null;
        AssignedDt = null; 
    }
    
}
