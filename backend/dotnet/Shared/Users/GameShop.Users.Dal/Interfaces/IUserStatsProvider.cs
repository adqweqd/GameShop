namespace GameShop.Users.Dal.Interfaces;

public interface IUserStatsProvider
{
    /// <summary>
    /// Возвращает количество уникальных игр в библиотеке пользователя.
    /// Зачем: Для поля GamesCount на странице Профиля.
    /// </summary>
    Task<int> GetGamesCountAsync(Guid userId);

    /// <summary>
    /// Возвращает количество оставленных пользователем комментариев.
    /// Зачем: Для поля CommentsCount на странице Профиля.
    /// </summary>
    Task<int> GetCommentsCountAsync(Guid userId);
}