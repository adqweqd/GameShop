using GameShop.Portal.Bll.Interfaces.Game;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Dto.Game.GameLibrary;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;
using GameShop.Users.Contracts.ValueObjects;
using MapsterMapper;

namespace GameShop.Portal.Bll.Implementation.Game;

public class GameLibraryService : IGameLibraryService
{
    private readonly IGameLibraryProvider _libraryProvider;
    private readonly IUserContext _userContext; 
    private readonly IMapper _mapper;

    public GameLibraryService(
        IGameLibraryProvider libraryProvider,
        IUserContext userContext,
        IMapper mapper)
    {
        _libraryProvider = libraryProvider ?? throw new ArgumentNullException(nameof(libraryProvider));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    } 
    
    public async Task<PaginatedList<GameLibraryDto>> GetLibraryAsync(GetLibraryRequest request)
    {
        var userId = _userContext.UserId;

        var dalRequest = new GetLibraryDalRequest(
            UserId: userId,
            SearchQuery: request.SearchQuery,
            Take: request.Take,
            Skip: request.Skip
        );
        
        var result = await _libraryProvider.GetLibraryAsync(dalRequest);
        
        return _mapper.Map<PaginatedList<GameLibraryDto>>(result);
    }
    
    public async Task<bool> HasGameAsync(int gameId)
    {
        var userId = _userContext.UserId;
        
       
        return await _libraryProvider.HasGameAsync(userId, gameId);
    }
}