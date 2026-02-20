namespace GameShop.Users.Contracts.ValueObjects;



/// <summary>
/// Контекст текущего аутентифицированного пользователя.
/// Используется в BLL слое для доступа к данным пользователя без зависимости от инфраструктуры.
/// </summary>
public interface IUserContext
{
    /// <summary>
    /// Уникальный идентификатор пользователя в системе.
    /// </summary>
    Guid UserId { get;  }
    
    /// <summary>
    /// SteamId пользователя (уникальный идентификатор из Steam).
    /// </summary>
    string SteamId { get;  }
    
    /// <summary>
    /// Никнейм / отображаемое имя пользователя.
    /// </summary>
    string Username { get;  }
    
    /// <summary>
    /// URL аватара пользователя (если есть).
    /// </summary>
    string? AvatarUrl { get;  }
    
    /// <summary>
    /// Роль пользователя в системе.
    /// </summary>
    UserRole Role { get;  }
    
    /// <summary>
    /// Дата и время регистрации пользователя.
    /// </summary>
    DateTimeOffset CreatedDt { get;  }
    
    /// <summary>
    /// Дата и время последнего обновления профиля.
    /// </summary>
    DateTimeOffset? UpdatedDt { get;  }
}