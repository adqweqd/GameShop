using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Persistence;

namespace GameShop.Portal.Dal.Interfaces.Genre;

public interface IGenreProvider : IBaseProvider<Contracts.Entities.Genres.Genre, int, IPortalDbContext>
{
    Task<IList<Contracts.Entities.Genres.Genre>> GetAllAsync();
}