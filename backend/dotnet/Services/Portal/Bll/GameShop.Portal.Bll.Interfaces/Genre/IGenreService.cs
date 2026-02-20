using GameShop.Portal.SharedContracts.Dto.Genre;
using GameShop.Portal.SharedContracts.Requests.Genres;

namespace GameShop.Portal.Bll.Interfaces.Genre;

public interface IGenreService
{
     Task<IList<GenreDto>> GetAllGenreAsync();
     
     Task<GenreDto> CreateGenreAsync(CreateGenreRequest request);
}