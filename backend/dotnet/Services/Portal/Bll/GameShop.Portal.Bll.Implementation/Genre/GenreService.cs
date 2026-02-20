using GameShop.Portal.Bll.Interfaces.Genre;
using GameShop.Portal.Dal.Interfaces.Genre;
using GameShop.Portal.SharedContracts.Dto.Genre;
using GameShop.Portal.SharedContracts.Requests.Genres;
using MapsterMapper;

namespace GameShop.Portal.Bll.Implementation.Genre;

public class GenreService : IGenreService
{
    private readonly IGenreProvider _genreProvider;
    private readonly IMapper _mapper;
    
    public GenreService(IGenreProvider genreProvider, IMapper mapper)
    {
        _genreProvider = genreProvider ?? throw new ArgumentNullException(nameof(genreProvider));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<IList<GenreDto>> GetAllGenreAsync()
    {
        var genre = await _genreProvider.GetAllAsync();
        
        return  _mapper.Map<IList<GenreDto>>(genre);
        
    }

    public async Task<GenreDto> CreateGenreAsync(CreateGenreRequest request)
    {
        var entity = new Contracts.Entities.Genres.Genre
        {
            Name = request.Name
        };
        
        var genre = await _genreProvider.CreateAsync(entity);
        
        return _mapper.Map<GenreDto>(genre);
    }
}