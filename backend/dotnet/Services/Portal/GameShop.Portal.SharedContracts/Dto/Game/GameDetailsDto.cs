using GameShop.Portal.SharedContracts.Dto.Genre;

namespace GameShop.Portal.SharedContracts.Dto.Game;

public record GameDetailsDto(
    int Id,
    string Name,
    string? Description,
    string? Developer,
    string? Publisher,
    DateTimeOffset? ReleaseDate,
    string? ImageUri,
    decimal Price,
    int? DiscountPercent,
    DateTimeOffset? DiscountUntil,
    decimal RatingAvg,
    int RatingCount,
    
    List<GenreDto> Genres,
    List<GameMediaDto> Media,
    List<GameLocalizationDto> Languages,
    SystemRequirementsDto? Requirements
);