using GameShop.Dal.Common.Interfaces;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.SharedContracts.Messages.Order;
using GameShop.Messages.SharedContracts.ValueOgjects;
using GameShop.Portal.Bll.Interfaces.Payment;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.SharedContracts.Dto.Payment;
using GameShop.Portal.SharedContracts.ValueObjects;
using GameShop.Users.Contracts.Entities.Transactions;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.WebApi.Common.Exceptions;
using GameShop.WebApi.Common.Exceptions.Base;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Portal.Bll.Implementation.Payment;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork<PortalDbContext> _uow;
    private readonly IMessageService _messageService;
    private readonly IUserContext _userContext; 

    public PaymentService(
        IUnitOfWork<PortalDbContext> uow, 
        IMessageService messageService,
        IUserContext userContext)
    {
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        _messageService = messageService ??  throw new ArgumentNullException(nameof(messageService));
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
    }

    /// <summary>
    /// Создание ссылки на оплату. Вызывается КЛИЕНТОМ.
    /// </summary>
    public async Task<string> CreatePaymentLinkAsync(int orderId)
    {
        var currentUserId = _userContext.UserId;

        var order = await _uow.ExecuteAsync(async ctx => 
            await ctx.Set<Contracts.Entities.Orders.Order>().AsNoTracking().FirstOrDefaultAsync(o => o.Id == orderId));

        if (order == null) 
            throw new EntityNotFoundException($"Заказ #{orderId} не найден.");
            
        if (order.UserId != currentUserId)
            throw new EntityNotFoundException($"Заказ #{orderId} не найден."); 

        if (order.Status != OrderStatus.Pending) 
            throw new BadRequestApiException("Заказ не готов к оплате или уже оплачен.");

        // --- СИМУЛЯЦИЯ РАБОТЫ С БАНКОМ (SDK) ---
        // В реальности тут код: var payment = await _yookassaClient.CreatePaymentAsync(...)
        
        // Генерируем "фейковую" ссылку, которая ведет на "фейковый" банк.
        // metadata: order_id нужен банку, чтобы вернуть его нам в вебхуке
        var bankUrl = $"https://fake-bank.com/pay?order_id={orderId}&amount={order.TotalPrice}&currency=RUB";
        
        return bankUrl;
    }

    public async Task ProcessNotificationAsync(PaymentDto notification)
    {
        Guid? targetUserId = null;

        await _uow.ExecuteAsync(async (ctx) =>
        {
            var order = await ctx.Set<Contracts.Entities.Orders.Order>()
                .FirstOrDefaultAsync(o => o.Id == notification.OrderId);

            if (order == null) return; 

            if (order.Status == OrderStatus.Paid) return;

            var transaction = new Transaction
            {
                UserId = order.UserId,
                OrderId = order.Id,
                Amount = notification.Amount,
                Type = TransactionType.ExternalPayment, 
                ExternalPaymentId = notification.PaymentId
            };

            await ctx.Set<Transaction>().AddAsync(transaction);

            order.Status = OrderStatus.Paid;

            targetUserId = order.UserId;
            
        });

        if (targetUserId.HasValue)
        {
            await PublishMessageAsync(
                notification.OrderId, 
                targetUserId.Value, 
                EntityActionType.Updated, 
                OrderStatus.Paid);
        }
    }

    
    private async Task PublishMessageAsync(int orderId, Guid userId, EntityActionType actionType, OrderStatus status)
    {
        var message = new OrderChangedMessage
        {
            OrderId = orderId,
            UserId = userId, 
            ActionType = actionType,
            Status = status.ToString()
        };

        await _messageService.Publish(message);
    }
}