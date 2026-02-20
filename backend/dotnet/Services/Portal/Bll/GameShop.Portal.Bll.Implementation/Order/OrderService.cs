using GameShop.Dal.Common.Interfaces;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.SharedContracts.Messages.Order;
using GameShop.Messages.SharedContracts.ValueOgjects;
using GameShop.Portal.Bll.Interfaces.Order;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.Orders;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Interfaces.Order;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Dto.Order;
using GameShop.Portal.SharedContracts.Requests.Orders;
using GameShop.Portal.SharedContracts.ValueObjects;
using GameShop.SharedContracts.Common;
using GameShop.Users.Contracts.ValueObjects;
using Hangfire;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;


namespace GameShop.Portal.Bll.Implementation.Order;

public class OrderService : IOrderService
{
    private readonly IGameLibraryProvider _libraryProvider;
    
    private readonly IUnitOfWork<PortalDbContext> _uow;
    private readonly IOrderProvider _orderProvider;
    private readonly IGameProvider _gameProvider;
    private readonly IUserContext _userContext;
    private readonly IMessageService _messageService;
    private readonly IBackgroundJobClient _jobClient;
    private readonly IMapper _mapper;

    public OrderService(
        IGameLibraryProvider libraryProvider,
        IUnitOfWork<PortalDbContext> uow,
        IOrderProvider orderProvider,
        IGameProvider gameProvider,
        IUserContext userContext,
        IMessageService messageService,
        IMapper mapper,
        IBackgroundJobClient jobClient)
    {
        _libraryProvider = libraryProvider ?? throw new ArgumentNullException(nameof(libraryProvider));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        _orderProvider = orderProvider ?? throw new ArgumentNullException(nameof(orderProvider));
        _gameProvider = gameProvider ?? throw new ArgumentNullException(nameof(gameProvider));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _jobClient = jobClient ?? throw new ArgumentNullException(nameof(jobClient));
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request)
    {
        var games = await _gameProvider.Set.AsNoTracking()
            .Where(g => request.GameId.Contains(g.Id))
            .ToListAsync();

        if (games.Count != request.GameId.Count)
            throw new KeyNotFoundException("Одна или несколько игр недоступны.");
        
        foreach (var gameId in request.GameId)
        {
            var alreadyPurchased = await _libraryProvider.HasGameAsync(_userContext.UserId, gameId);
            if (alreadyPurchased)
            {
                throw new Exception($"Игра с ID {gameId} уже есть в вашей библиотеке.");
            }
        }

        const int maxRetries = 3;
        int currentRetry = 0;

        while (true)
        {
            try
            {
                var createdOrder = await _uow.ExecuteAsync(async (ctx) =>
                {
                    var orderItems = new List<OrderItem>();
                    decimal totalPrice = 0;

                    foreach (var game in games)
                    {
                        var finalPrice = CalculatePriceWithDiscount(game);
                        totalPrice += finalPrice;
                        
                        var key = await ctx.Set<GameKey>()
                            .Where(k => k.GameId == game.Id && k.Status == GameKeyStatus.Available)
                            .OrderBy(k => k.Id)
                            .FirstOrDefaultAsync();

                        if (key == null)
                        {
                            throw new InvalidOperationException($"Ключи для игры '{game.Name}' закончились.");
                        }
                        
                        key.Reserve(_userContext.UserId);
                        
                        ctx.Entry(key).State = EntityState.Modified;

                        orderItems.Add(new OrderItem
                        {
                            GameId = game.Id,
                            GameKey = key,
                            PriceAtPurchase = finalPrice
                        });
                    }

                    var order = new Contracts.Entities.Orders.Order
                    {
                        UserId = _userContext.UserId,
                        TotalPrice = totalPrice,
                        Status = OrderStatus.Pending,
                        CreatedDt = DateTimeOffset.UtcNow,
                        Items = orderItems
                    };

                    await ctx.Set<Contracts.Entities.Orders.Order>().AddAsync(order);
                    return order;
                });

                
                _jobClient.Schedule<IOrderService>(
                    svc => svc.CancelUnpaidOrderAsync(createdOrder.Id),
                    TimeSpan.FromMinutes(15)
                );
               
                await PublishMessageAsync(createdOrder.Id, EntityActionType.Created, OrderStatus.Pending);

                return _mapper.Map<OrderDto>(createdOrder);
            }
            catch (DbUpdateConcurrencyException)
            {
                currentRetry++;
                if (currentRetry >= maxRetries) throw new Exception("Высокая нагрузка на сервис. Пожалуйста, повторите попытку."); //сделать свой эксцепшн
                await Task.Delay(100);
            }
        }
    }

    public async Task CancelUnpaidOrderAsync(int orderId)
    {
        await _uow.ExecuteAsync(async (ctx) =>
        {
            var order = await ctx.Set<Contracts.Entities.Orders.Order>()
                .Include(o => o.Items)
                .ThenInclude(oi => oi.GameKey)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null || order.Status != OrderStatus.Pending) return;

            order.Status = OrderStatus.Cancelled;
            
            foreach (var item in order.Items)
            {
                if (item.GameKey != null)
                {
                    item.GameKey.Release(); 
                    
                    ctx.Entry(item.GameKey).State = EntityState.Modified;
                }
            }
        });
        
        await PublishMessageAsync(orderId, EntityActionType.Updated, OrderStatus.Cancelled);
    }
    
    private async Task PublishMessageAsync(int orderId, EntityActionType actionType, OrderStatus status)
    {
        var message = new OrderChangedMessage
        {
            OrderId = orderId,
            UserId = _userContext.UserId, 
            ActionType = actionType,
            Status = status.ToString()
        };

        await _messageService.Publish(message);
    }

    private static decimal CalculatePriceWithDiscount(Contracts.Entities.Games.Game game)
    {
        bool hasActiveDiscount = game.DiscountPercent.HasValue 
                                 && (!game.DiscountUntil.HasValue || game.DiscountUntil > DateTimeOffset.UtcNow);

        if (!hasActiveDiscount) return game.Price;

        var multiplier = 1.0m - (game.DiscountPercent!.Value / 100.0m);
        return Math.Round(game.Price * multiplier, 2);
    }
    
    public async Task<PaginatedList<OrderDto>> GetUserOrdersAsync(GetOrderListRequest request)
    {
        if (request.UserId != _userContext.UserId) throw new UnauthorizedAccessException();
        var result = await _orderProvider.GetUserOrdersAsync(request);
        return _mapper.Map<PaginatedList<OrderDto>>(result);
    }

    public async Task<OrderDto> GetOrderDetailsAsync(int orderId)
    {
        var order = await _orderProvider.GetOrderDetailsAsync(orderId, _userContext.UserId);
        if (order == null) throw new KeyNotFoundException();
        return _mapper.Map<OrderDto>(order);
    }
}