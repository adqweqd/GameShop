using GameShop.Portal.Bll.Interfaces.Payment;
using GameShop.Portal.SharedContracts.Dto.Payment;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers.Payment;


[ApiController]
[Route("payments")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    
    public PaymentController(IPaymentService service)
    {
        _paymentService = service ?? throw new ArgumentNullException(nameof(service));
    }
    
    /// <summary>
    /// Генерирует ссылку на оплату.
    /// </summary>
    [HttpPost("create-link")]
    public async Task<ActionResult> CreateLink([FromBody] int orderId)
    {
        var url = await _paymentService.CreatePaymentLinkAsync(orderId);
        
        return Ok(new { url });
    }

    /// <summary>
    /// Webhook для банка.
    /// </summary>
    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook([FromBody] PaymentDto notification)
    {
        await _paymentService.ProcessNotificationAsync(notification);
        
        return Ok();
    }
}
    