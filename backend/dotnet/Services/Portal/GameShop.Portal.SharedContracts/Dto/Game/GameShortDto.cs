namespace GameShop.Portal.SharedContracts.Dto.Game;

public record GameShortDto(
    int Id,
    string Name,
    string? ImageUri,
    decimal Price,
    int? DiscountPercent,
    decimal RatingAvg,
    int RatingCount,
    bool IsReleased 
);