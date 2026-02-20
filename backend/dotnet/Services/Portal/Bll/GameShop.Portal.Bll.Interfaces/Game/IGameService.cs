using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Bll.Interfaces.Game;

public interface IGameService
{
    Task<PaginatedList<GameShortDto>> GetCatalogAsync(GetGameRequest request);

    Task<PaginatedList<GameShortDto>> GetBestSellersAsync(GetQueryGameRequest request);

    Task<PaginatedList<GameShortDto>> GetNewArrivalsAsync(GetQueryGameRequest request);

    Task<GameDetailsDto> GetDetailsAsync(int id);
    
    Task<GameDetailsDto> CreateAsync(CreateGameRequest request);
    
    Task SoftDeleteAsync(int id, string? reason = null);
    
    Task HardDeleteAsync(int id);
    
    Task RestoreAsync(int id);
}   