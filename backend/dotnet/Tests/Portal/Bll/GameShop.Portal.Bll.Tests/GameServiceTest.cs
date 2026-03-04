using GameShop.Dal.Common.ValueObjects;
using GameShop.Portal.Bll.Implementation.Game;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.Genres;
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
            _genreProvider.Object
        );
    }
    
    [Fact]
    public async Task GetCatalogAsync_ValidRequest_ReturnsPaginatedList()
    {
        //Arrange
        var request = new GetGameRequest(
            SearchQuery: null,
            GenreId: new List<int>() { 1, 4, 5 },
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
            Name: g.Name,
            ImageUri: "",
            Price: g.Price,
            DiscountPercent: null,
            RatingAvg: 5,
            RatingCount: 5,
            IsReleased: true
        )).ToList();

        var pagedDtoResult = new PaginatedList<GameShortDto>(
            Items: expectedDtoItems,
            Take: request.Take,
            Skip: request.Skip,
            TotalCount: 3);

        _gameProvider.Setup(x => x.GetGamesAsync(request)).ReturnsAsync(pagedDataFromDal);
        _mapperMock.Setup(x => x.Map<PaginatedList<GameShortDto>>(pagedDataFromDal)).Returns(pagedDtoResult);

        //Act
        var result = await _gameService.GetCatalogAsync(request);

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
        string name = "Divinity Original Sin";
        decimal price = 1500;

        var gameFromDb = new Game()
        {
            Id = gameId,
            Name = name,
            Price = price
        };

        var expectedDto = ExpectedGameDetailsDto(gameId, name, price);


        _gameProvider.Setup(x => x.GetDetailsAsync(gameId)).ReturnsAsync(gameFromDb);

        _mapperMock.Setup(x => x.Map<GameDetailsDto>(gameFromDb)).Returns(expectedDto);

        //Act
        var result = await _gameService.GetDetailsAsync(gameId);

        //Assert
        Assert.Same(expectedDto, result);
        _mapperMock.Verify(x => x.Map<GameDetailsDto>(gameFromDb), Times.Once);
    }


    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsGameDetailsDto()
    {
        // Arrange
        var request = GetValidRequest();
        
        var existingGenres = new List<Genre>
        {
            new() { Id = 1, Name = "Action" }
        };
        
        var createdGame = new Game { Id = 100, Name = "Risen", Price = 1500 };
        var gameFromDb = new Game { Id = 100, Name = request.Name };
        var expectedDto = ExpectedGameDetailsDto(id: 100, name: request.Name, price: request.Price);
        
        _genreProvider.Setup(p => p.GetAllAsync()).ReturnsAsync(existingGenres);
        _gameProvider.Setup(p => p.CreateAsync(It.IsAny<Game>()))
            .ReturnsAsync(createdGame);
        
        _gameProvider.Setup(p => p.GetDetailsAsync(createdGame.Id))
            .ReturnsAsync(gameFromDb);
        
        _mapperMock.Setup(m => m.Map<GameDetailsDto>(gameFromDb))
            .Returns(expectedDto);

        // Act
        var result = await _gameService.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        _mapperMock.Verify(x => x.Map<GameDetailsDto>(gameFromDb), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_GameDetailsNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var request = GetValidRequest();
        var createdGame = new Game { Id = 100, Name = "Risen", Price = 1500 };

        _genreProvider.Setup(p => p.GetAllAsync())
            .ReturnsAsync(new List<Genre>());

        _gameProvider.Setup(p => p.CreateAsync(It.IsAny<Game>()))
            .ReturnsAsync(createdGame);

        _gameProvider.Setup(p => p.GetDetailsAsync(createdGame.Id))
            .ReturnsAsync((Game)null!);

        // Act & Assert
        var result = await Assert.ThrowsAsync<EntityNotFoundException>(() => _gameService.CreateAsync(request));

        Assert.Equal($"Game with id {createdGame.Id} not found", result.Message);
        _mapperMock.Verify(m => m.Map<GameDetailsDto>(It.IsAny<Game>()), Times.Never);
    }

    //Для Create методов
    private CreateGameRequest GetValidRequest()
    {
        return new CreateGameRequest(Name: "Risen",
            Description: "Описание",
            Price: 1500,
            Developer: "Студия",
            Publisher: "Издатель",
            ImageUrl: null,
            ReleaseDate: DateTime.UtcNow,
            GenreIds: new List<int> { 1 },

            SystemRequirement: new CreateSystemRequirement(
                MinOs: "Windows 10 64-bit",
                MinCpu: "Intel Core i5-4460",
                MinRam: "8 GB",
                MinGpu: "NVIDIA GeForce GTX 960",
                MinStorage: "50 GB HDD",

                RecOs: "Windows 11 64-bit",
                RecCpu: "Intel Core i7-8700K",
                RecRam: "16 GB",
                RecGpu: "NVIDIA GeForce RTX 2070",
                RecStorage: "50 GB SSD"
            ),
            Media: new List<CreateGameMediaRequest>
            {
                new CreateGameMediaRequest("", MediaType.Screenshot),
                new CreateGameMediaRequest("", MediaType.Trailer)
            },

            Languages: new List<CreateGameLocalizationRequest>
            {
                new CreateGameLocalizationRequest("English", Ui: true, Audio: true, Subtitles: true),
                new CreateGameLocalizationRequest("Russian", Ui: true, Audio: false, Subtitles: true)
            }
        );
    }
    
    private GameDetailsDto ExpectedGameDetailsDto(
        int id = 100, 
        string name = "Игра", 
        decimal price = 1500)
    {
        return new GameDetailsDto(
            Id: id,
            Name: name,
            Description: null,
            Developer: null,
            Publisher: "",
            ReleaseDate: null,
            ImageUri: "",
            Price: price,
            DiscountPercent: null,
            DiscountUntil: null,
            RatingAvg: 0,
            RatingCount: 0,
            Genres: new List<GenreDto>(),
            Media: new List<GameMediaDto>(),
            Languages: new List<GameLocalizationDto>(),
            Requirements: null
        );
    }
}