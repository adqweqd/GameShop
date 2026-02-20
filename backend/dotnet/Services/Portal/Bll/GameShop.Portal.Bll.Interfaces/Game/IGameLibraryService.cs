using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Dto.Game.GameLibrary;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Bll.Interfaces.Game;

public interface IGameLibraryService
{
    Task<PaginatedList<GameLibraryDto>> GetLibraryAsync(GetLibraryRequest request);
    Task<bool> HasGameAsync(int gameId);
}