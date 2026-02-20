using GameShop.Dal.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.SharedContracts.Messages.Cart;
using GameShop.Messages.SharedContracts.ValueOgjects;
using GameShop.Portal.Bll.Interfaces.Cart;
using GameShop.Portal.Contracts.Entities.CartUser;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Dal.Interfaces.Cart;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Dto.Cart;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.WebApi.Common.Exceptions;
using Hangfire;
using MapsterMapper;

namespace GameShop.Portal.Bll.Implementation.Cart;

public class CartService : ICartService
{
    private readonly ICartProvider _cartProvider;
    private readonly IGameProvider _gameProvider;
    private readonly IMessageService _messageService;
    private readonly IMapper _mapper;
    private readonly IUserContext _userContext;

    public CartService(
        IMapper mapper,
        IUserContext userContext,
        ICartProvider cartProvider,
        IGameProvider gameProvider,
        IBackgroundJobClient jobClient,
        IMessageService messageService)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _cartProvider = cartProvider ?? throw new ArgumentNullException(nameof(cartProvider));
        _gameProvider = gameProvider ?? throw new ArgumentNullException(nameof(gameProvider));
        _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
    }
  
    public async Task<CartDto> GetUserCartAsync()
    {
        var userId = _userContext.UserId; 
        
        var entity = await _cartProvider.GetCartAsync(userId);
        if (entity is null)
        {
            return new CartDto(userId, 0, 0, new List<CartItemDto>());
        }

        return _mapper.Map<CartDto>(entity);
    }
    
    public async Task AddToCartAsync(int gameId)
    {
        var userId = _userContext.UserId;

        var game = await _gameProvider.GetAsync(gameId, EntityTrackingType.NoTracking);
        
        if (game is null) throw new EntityNotFoundException($"Game {gameId} not found");
        if (game.IsDeleted) throw new InvalidOperationException("Cannot add deleted game to cart");

     
        var cart = await _cartProvider.GetCartAsync(userId);
        if (cart is null)
        {
            var newCart = new Contracts.Entities.CartUser.Cart { Id = userId };
            await _cartProvider.CreateAsync(newCart);
        }
        else if (cart.Items.Any(x => x.GameId == gameId))
        {
            return; 
        }
        
        decimal finalPrice = CalculateFinalPrice(game);

        var newItem = new CartItem
        {
            CartUserId = userId,
            GameId = game.Id,
            PriceSnapshot = finalPrice
        };
        
        await _cartProvider.AddToCartAsync(newItem);
        
        await PublishCartChangedAsync(userId, EntityActionType.Updated);
    }
  
    public async Task RemoveItemAsync(int gameId)
    {
        var userId = _userContext.UserId;

        await _cartProvider.RemoveItemAsync(userId, gameId);

        await PublishCartChangedAsync(userId, EntityActionType.Deleted);
        
    }
    
    public async Task ClearCartAsync()
    {
        var userId = _userContext.UserId;
        
        await _cartProvider.ClearCartAsync(userId);
        
        await PublishCartChangedAsync(userId, EntityActionType.Deleted);
    }
    
    private decimal CalculateFinalPrice(Contracts.Entities.Games.Game game)
    {
        if (game.DiscountPercent.HasValue && 
            game.DiscountPercent > 0 &&
            (!game.DiscountUntil.HasValue || game.DiscountUntil > DateTimeOffset.UtcNow))
        {
            return game.Price * (1 - (game.DiscountPercent.Value / 100m));
        }
        return game.Price;
    }

    private async Task PublishCartChangedAsync(Guid userId, EntityActionType actionType)
    {
        var message = new CartChangedMessage
        {
            UserId = userId,
            ActionType = actionType
        };
        
        await _messageService.Publish(message);
    }
}