using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Dal.Interfaces.Game;

public interface IGameLibraryProvider : IBaseProvider<GameLibrary, int, IPortalDbContext>
{
    Task<PaginatedList<GameLibrary>> GetLibraryAsync(GetLibraryDalRequest dalRequest);

    Task<bool> HasGameAsync(Guid userId, int gameId);
}