using System.Net;
using GameShop.WebApi.Common.Exceptions.Base;

namespace GameShop.WebApi.Common.Exceptions.Transaction;

public class PaymentFailedException : BadRequestApiException
{
    public override HttpStatusCode StatusCode => HttpStatusCode.BadRequest;
    
    public override string ErrorCode => "PAYMENT_FAILED";

    public PaymentFailedException(string? message = "Payment transaction failed", Exception? innerException = null)
        : base(message, innerException)
    {
    }
}