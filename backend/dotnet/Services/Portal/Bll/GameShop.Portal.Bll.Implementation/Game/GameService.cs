using GameShop.Dal.Common.ValueObjects;
using GameShop.Portal.Bll.Interfaces.Game;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.SystemRequirement;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Interfaces.Genre;
using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.Portal.SharedContracts.ValueObjects;
using GameShop.SharedContracts.Common;
using GameShop.WebApi.Common.Exceptions;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Portal.Bll.Implementation.Game;

public class GameService : IGameService
{
    private readonly IGenreProvider _genreProvider;
    private readonly IGameProvider _gameProvider;
    private readonly IMapper _mapper;

    public GameService(IGameProvider gameProvider, IMapper mapper, IGenreProvider genreProvider)
    {
        _genreProvider = genreProvider ?? throw new ArgumentNullException(nameof(genreProvider));
        _gameProvider = gameProvider ?? throw new ArgumentNullException(nameof(gameProvider));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PaginatedList<GameShortDto>> GetCatalogAsync(GetGameRequest request)
    {
        var pagedGames = await _gameProvider.GetGamesAsync(request);
        return _mapper.Map<PaginatedList<GameShortDto>>(pagedGames);
    }

    public async Task<PaginatedList<GameShortDto>> GetBestSellersAsync(GetQueryGameRequest qrequest)
    {
        
        var request = new GetGameRequest(
            SearchQuery: null,
            GenreId: null,
            MinPrice: null,
            MaxPrice: null,
            OnlyInStock: null,
            OnlyDiscounted: null,
            SortBy: GameSortBy.Popularity, 
            SortMode: OrderByMode.Desc,
            Take: qrequest.Take,
            Skip: qrequest.Skip
        );

        var result = await _gameProvider.GetGamesAsync(request);
        return _mapper.Map<PaginatedList<GameShortDto>>(result);
    }

    public async Task<PaginatedList<GameShortDto>> GetNewArrivalsAsync(GetQueryGameRequest qrequest)
    {
        var request = new GetGameRequest(
            SearchQuery: null,
            GenreId: null,
            MinPrice: null,
            MaxPrice: null,
            OnlyInStock: null,
            OnlyDiscounted: null,
            SortBy: GameSortBy.ReleaseDate, 
            SortMode: OrderByMode.Desc,
            Take: qrequest.Take,
            Skip: qrequest.Skip
        );

        var result = await _gameProvider.GetGamesAsync(request);
        return _mapper.Map<PaginatedList<GameShortDto>>(result);
    }

    public async Task<GameDetailsDto> GetDetailsAsync(int id)
    {
        var game = await _gameProvider.GetDetailsAsync(id);

        if (game is null)
        {
            throw new EntityNotFoundException($"Game with id {id} not found");
        }

        return _mapper.Map<GameDetailsDto>(game);
    }

    public async Task<GameDetailsDto> CreateAsync(CreateGameRequest request)
    {
        var allGenres = await _genreProvider.GetAllAsync();
        var genres = allGenres.Where(g => request.GenreIds.Contains(g.Id)).ToList();
        var entity = new Contracts.Entities.Games.Game
        {
            Name = request.Name,
            Description = request.Description,
            Price =  request.Price,
            Developer =  request.Developer,
            Publisher = request.Publisher,
            ImageUri = request.ImageUrl,
            ReleaseDate = request.ReleaseDate,
            Genres =  genres,
            Requirements = new SystemRequirements
            {
                MinCpu = request.SystemRequirement.MinCpu,
                MinGpu = request.SystemRequirement.MinGpu,
                MinRam = request.SystemRequirement.MinRam,
                MinOs = request.SystemRequirement.MinOs,
                MinStorage = request.SystemRequirement.MinStorage,
                RecCpu = request.SystemRequirement.RecCpu,
                RecGpu = request.SystemRequirement.RecGpu,
                RecOs = request.SystemRequirement.RecOs,
                RecRam = request.SystemRequirement.RecRam,
                RecStorage = request.SystemRequirement.RecStorage
            },
            Media = request.Media.Select(m => new GameMedia
            { 
                Url = m.Url,
                Type = m.Type
            }).ToList(),
            Languages = request.Languages.Select(l => new GameLocalization
            {
                LanguageName = l.LanguageName,
                Ui = l.Ui,
                Audio = l.Audio,
                Subtitles = l.Subtitles
            }).ToList()
                
        };
        var game = await _gameProvider.CreateAsync(entity);
        
        var result = await _gameProvider.GetDetailsAsync(game.Id);
        
        if (result is null)
        {
            throw new EntityNotFoundException($"Game with id {game.Id} not found");
        }
        return _mapper.Map<GameDetailsDto>(result);
    }

    public async Task SoftDeleteAsync(int id, string? reason = null)
    {
        await _gameProvider.DeleteAsync(id, reason);
    }

    public async Task HardDeleteAsync(int id)
    {
        await _gameProvider.HardDeleteAsync(id);
    }
    
    public async Task RestoreAsync(int id)
    {
        await _gameProvider.RestoreAsync(id);
    }
}