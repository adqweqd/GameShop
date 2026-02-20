using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;

namespace GameShop.Portal.Dal.Interfaces.Game;

public interface IGameProvider : IBaseProvider<Contracts.Entities.Games.Game, int, IPortalDbContext>
{
    Task<PaginatedList<Contracts.Entities.Games.Game>> GetGamesAsync(GetGameRequest request);
    
    Task<Contracts.Entities.Games.Game?> GetDetailsAsync(int id);
}
    