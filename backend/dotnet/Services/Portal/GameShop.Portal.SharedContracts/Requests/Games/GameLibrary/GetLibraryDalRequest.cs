namespace GameShop.Portal.SharedContracts.Requests.Games;

public record GetLibraryDalRequest(
    Guid UserId,             
    string? SearchQuery,    
    int? Take,
    int? Skip
);