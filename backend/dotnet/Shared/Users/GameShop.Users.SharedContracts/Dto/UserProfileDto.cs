namespace GameShop.Users.SharedContracts.Dto;

/// <summary>
/// DTO для страницы профиля. Содержит только базовые данные и статистику.
/// </summary>
public record UserProfileDto(
    Guid Id,
    string Username,
    string? AvatarUrl,
    int GamesCount,
    int CommentsCount
);