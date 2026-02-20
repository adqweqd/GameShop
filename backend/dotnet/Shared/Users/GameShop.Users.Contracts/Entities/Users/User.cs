using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Users.Contracts.Entities.Transactions;
using GameShop.Users.Contracts.ValueObjects;




namespace GameShop.Users.Contracts.Entities.Users;

[Table("user", Schema = DatabaseConsts.UserSchema)]
public class User : ISoftDelete, IEntity<Guid>
{
    [Key]
    [Column("id")]
    public Guid Id { get; init; }

    /// <summary>Уникальный SteamId (из внешней авторизации).</summary>
    [Column("steam_id")]
    public required string SteamId { get; init; }
    
    //soft delete
    [Column("is_deleted")]
    public bool IsDeleted { get; set; }      
    
    //soft delete
    [Column("deleted_dt")]
    public DateTimeOffset? DeletedDt { get; set; }   
    
    //soft delete
    [Column("deleted_reason")]
    public string? DeletedReason { get; set; } 
    
    /// <summary>Никнейм / отображаемое имя.</summary>
    [Column("username")]
    public required string Username { get; set; }

    /// <summary>URL аватара (Steam или загруженный).</summary>
    [Column("avatar_url")]
    public string? AvatarUrl { get; set; }

    /// <summary>Роль пользователя (enum: Admin/User).</summary>
    [Column("role")]
    public UserRole Role { get; set; } = UserRole.User;

    /// <summary>Дата регистрации.</summary>
    [Column("created_dt")]
    public DateTimeOffset CreatedDt { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>Дата последнего обновления профиля.</summary>
    [Column("updated_dt")]
    public DateTimeOffset? UpdatedDt { get; set; }

    public IList<Transaction> Transactions { get; init; } = new List<Transaction>();
}
