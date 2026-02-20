using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Consts;
using GameShop.Portal.Contracts.Entities.Genres;
using GameShop.Portal.Contracts.Entities.CartUser;
using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Portal.Contracts.Entities.Orders;
using GameShop.Portal.Contracts.Entities.SystemRequirement;

namespace GameShop.Portal.Contracts.Entities.Games;

[Table("game", Schema = DatabaseConsts.PortalSchema)]
public class Game : ISoftDelete, IEntity<int>
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; init; }
    
    //навигация
    public SystemRequirements? Requirements { get; init; } 
    
    //soft delete
    [Column("is_deleted")]
    public bool IsDeleted { get; set; }      
    
    //soft delete
    [Column("deleted_dt")]
    public DateTimeOffset? DeletedDt { get; set; }   
    
    //soft delete
    [Column("deleted_reason")]
    public string? DeletedReason { get; set; } 
    
    /// <summary>Название игры.</summary>
    [Column("name")]
    [MaxLength(200)]
    public required string Name { get; set; }
    
    /// <summary>Ссылка на главное изображение (обложка/превью).</summary>
    [Column("image_uri")]
    public string? ImageUri { get; set; }
    
    /// <summary>Краткое/полное описание.</summary>
    [Column("description")]
    public string? Description { get; set; }
    
    /// <summary>Базовая цена (в валюте сайта).</summary>
    [Column("price")]
    public decimal Price { get; set; }

    /// <summary>Процент скидки (0-100) если есть.</summary>
    [Column("discount_percent")]
    public int? DiscountPercent { get; set; }

    /// <summary>Действует ли скидка до этой даты (UTC).</summary>
    [Column("discount_until")]
    public DateTimeOffset? DiscountUntil { get; set; }

    /// <summary>Разработчик (строка).</summary>
    [Column("developer")]
    public string? Developer { get; set; }

    /// <summary>Издатель (строка).</summary>
    [Column("publisher")]
    public string? Publisher { get; set; }

    /// <summary>Дата релиза.</summary>
    [Column("release_date")]
    public DateTimeOffset? ReleaseDate { get; set; }

    /// <summary>Дата создания записи.</summary>
    [Column("created_dt")]
    public DateTimeOffset CreatedDt { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>Дата обновления записи.</summary>
    [Column("updated_dt")]
    public DateTimeOffset? UpdatedDt { get; set; }

    // Кэш поля для быстрого отображения средней оценки и количества (обновляет сервис).
    /// <summary>Средний рейтинг (кеш).</summary>
    [Column("rating_avg")]
    public decimal RatingAvg { get; set; }

    /// <summary>Кол-во оценок (кеш).</summary>
    [Column("rating_count")]
    public int RatingCount { get; set; }
    
    public IList<Genre> Genres { get; init; } = new List<Genre>();
    public IList<GameMedia> Media { get; init; } =  new List<GameMedia>();
    public IList<GameLocalization> Languages { get; init; } =  new List<GameLocalization>();
    public IList<Comment> Comments { get; init; } = new List<Comment>();
    public IList<GameKey> Keys { get; init; } =  new List<GameKey>();
    public IList<OrderItem> OrderItems { get; init; } = new List<OrderItem>();
    public IList<CartItem> CartItems { get; init; } = new List<CartItem>();
    public IList<GameLibrary> UserGameLibraries { get; init; } = new List<GameLibrary>();
}
