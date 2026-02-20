namespace GameShop.Portal.SharedContracts.Requests.Games;

public record GetLibraryRequest(
    string? SearchQuery, 
    int Take = 10,
    int Skip = 0
);