using GameShop.Dal.Common.Interfaces;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Dal.Persistence;

namespace GameShop.Users.Dal.Interfaces;

public interface IUserProvider : IBaseProvider<User, Guid, IUserDbContext>
{
    /// <summary>
    /// Получает пользователя по SteamId.
    /// Используется в сервисе авторизации:
    /// 1. Если нет -> создает нового.
    /// 2. Если есть -> обновляет AvatarUrl и возвращает.
    /// </summary>
    Task<User?> GetBySteamIdAsync(string steamId);
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetBySteamIdWithDeletedAsync(string steamId);
    Task<User?> GetCachedUserBySteamIdAsync(string steamId);
}