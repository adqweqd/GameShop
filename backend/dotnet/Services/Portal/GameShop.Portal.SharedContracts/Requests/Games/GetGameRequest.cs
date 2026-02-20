using GameShop.Dal.Common.ValueObjects;
using GameShop.Portal.SharedContracts.ValueObjects;

namespace GameShop.Portal.SharedContracts.Requests.Games;

public record GetGameRequest(
    string? SearchQuery,     
    List<int>? GenreId,     
    decimal? MinPrice,       
    decimal? MaxPrice,       
    bool? OnlyInStock,       
    bool? OnlyDiscounted,    
    GameSortBy SortBy,       
    OrderByMode SortMode,    
    int? Take,               
    int? Skip                
);