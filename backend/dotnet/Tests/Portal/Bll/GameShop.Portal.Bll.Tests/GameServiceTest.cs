using GameShop.Dal.Common.ValueObjects;
using GameShop.Portal.Bll.Implementation.Game;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Interfaces.Genre;
using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Dto.Genre;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.Portal.SharedContracts.ValueObjects;
using GameShop.SharedContracts.Common;
using GameShop.WebApi.Common.Exceptions;
using MapsterMapper;
using Moq;

namespace GameShop.Portal.Bll.Tests;

public class GameServiceTest
{
    private readonly Mock<IGenreProvider> _genreProvider;
    private readonly Mock<IGameProvider> _gameProvider;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GameService _gameService;

    public GameServiceTest()
    {
        _genreProvider = new Mock<IGenreProvider>();
        _gameProvider = new Mock<IGameProvider>();
        _mapperMock = new Mock<IMapper>();

        _gameService = new GameService(
            _gameProvider.Object,
            _mapperMock.Object,
            _genreProvider.Object);
    }

    [Fact]
    public async Task GetCatalogAsync_ValidRequest_ReturnsPaginatedList()
    {
        //Arrange
        var request = new GetGameRequest(
            SearchQuery:null,
            GenreId:new List<int>(){1,4,5},
            MinPrice: null,
            MaxPrice: null,
            OnlyInStock: null,
            OnlyDiscounted: null,
            SortBy: GameSortBy.Name,
            SortMode: OrderByMode.Desc,
            Take: 10,
            Skip: 0);

        var games = new List<Game>()
        {
            new Game { Id = 1, Name = "Divinity Original Sin", Price = 1000 },
            new Game { Id = 2, Name = "Risen", Price = 1500 },
            new Game { Id = 3, Name = "Fable", Price = 2500 },
        };

        var pagedDataFromDal = new PaginatedList<Game>(
            Items: games,
            Skip: request.Skip,
            Take: request.Take,
            TotalCount: 3);

        var expectedDtoItems = games.Select(g => new GameShortDto(
            Id: g.Id,
            Name:g.Name,
            ImageUri:"",
            Price:g.Price,
            DiscountPercent:null,
            RatingAvg:5,
            RatingCount:5,
            IsReleased:true 
            )).ToList();
        
        var pagedDtoResult = new PaginatedList<GameShortDto>(
            Items:expectedDtoItems,
            Take:request.Take,
            Skip:request.Skip,
            TotalCount:3);
        
        _gameProvider.Setup(x => x.GetGamesAsync(request)).ReturnsAsync(pagedDataFromDal);
        _mapperMock.Setup(x => x.Map<PaginatedList<GameShortDto>>(pagedDataFromDal)).Returns(pagedDtoResult);
        
        //Act
        var result = await  _gameService.GetCatalogAsync(request);
        
        //Assert
        Assert.NotNull(result);
        
        _gameProvider.Verify(x => x.GetGamesAsync(request), Times.Once);
        _mapperMock.Verify(x => x.Map<PaginatedList<GameShortDto>>(pagedDataFromDal), Times.Once); 
    }

    [Fact]
    public async Task GetDetailsAsync_IdIsNull_EntityNotFoundException()
    {
        //Arrange
        int gameId = 5;
        
        _gameProvider.Setup(x => x.GetDetailsAsync(gameId)).ReturnsAsync((Game)null!);
        
        //Act+Assert
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _gameService.GetDetailsAsync(gameId));
    }

    [Fact]
    public async Task GetDetailsAsync_ValidRequest_ReturnsEntity()
    {
        //Arrange
        int gameId = 5;

        var gameFromDb = new Game()
        {
            Id = gameId,
            Name = "Divinity Original Sin",
            Price = 1500
        };

        var expectedDto = new GameDetailsDto(
            Id: gameId,
            Name: "Divinity Original Sin",
            Description: null,
            Developer: null,
            Publisher: "",
            ReleaseDate: null,
            ImageUri: "",
            Price: 1500,
            DiscountPercent: null,
            DiscountUntil: null,
            RatingAvg: 0,
            RatingCount: 0,
            Genres: new List<GenreDto>(),
            Media: new List<GameMediaDto>(),
            Languages: new List<GameLocalizationDto>(),
            Requirements: null
        );

        
        _gameProvider.Setup(x=>x.GetDetailsAsync(gameId)).ReturnsAsync(gameFromDb);
        
        _mapperMock.Setup(x => x.Map<GameDetailsDto>(gameFromDb)).Returns(expectedDto);

        //Act
        var result = await _gameService.GetDetailsAsync(gameId);
        
        //Assert
        Assert.Same(expectedDto, result);
        _mapperMock.Verify(x => x.Map<GameDetailsDto>(gameFromDb), Times.Once);
    }
    
    
    
    
    
    
    

    
    
    
    
    
    
    
    
    
    
    
}