using GameShop.Portal.SharedContracts.Dto.Payment;

namespace GameShop.Portal.Bll.Interfaces.Payment;

public interface IPaymentService
{
    Task<string> CreatePaymentLinkAsync(int orderId);

    Task ProcessNotificationAsync(PaymentDto notification);
}