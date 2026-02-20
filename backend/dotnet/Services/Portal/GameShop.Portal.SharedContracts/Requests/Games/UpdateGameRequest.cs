namespace GameShop.Portal.SharedContracts.Requests.Games;

/// <summary>
/// Запрос на обновление игры.
/// </summary>
public record UpdateGameRequest(
    string Name,
    string? Description,
    decimal Price,
    int? DiscountPercent,
    DateTimeOffset? DiscountUntil,
    string? ImageUri
);