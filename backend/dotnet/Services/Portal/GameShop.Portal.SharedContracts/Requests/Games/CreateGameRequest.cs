namespace GameShop.Portal.SharedContracts.Requests.Games;

public record CreateGameRequest(
    string Name,
    string? Description,
    decimal Price,
    string? Developer,
    string? Publisher,
    DateTimeOffset? ReleaseDate,
    string? ImageUrl,
    
    List<CreateGameLocalizationRequest> Languages,
    List<int> GenreIds,
    List<CreateGameMediaRequest> Media,
    CreateSystemRequirement  SystemRequirement
);