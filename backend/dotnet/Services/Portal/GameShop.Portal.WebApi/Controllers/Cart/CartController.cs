using GameShop.Portal.Bll.Interfaces.Cart;
using GameShop.Portal.SharedContracts.Dto.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers.Cart;

[ApiController]
[Authorize] 
[Route("cart")]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

   
    [HttpGet]
    public async Task<CartDto> GetCartAsync()
    {
        return await _service.GetUserCartAsync();
    }

  
    [HttpPost("items/{gameId:int}")]
    public async Task<IActionResult> AddToCartAsync([FromRoute] int gameId)
    {
        await _service.AddToCartAsync(gameId);
        return Ok();
    }

    [HttpDelete("items/{gameId:int}")]
    public async Task<IActionResult> RemoveFromCartAsync([FromRoute] int gameId)
    {
        await _service.RemoveItemAsync(gameId);
        return Ok();
    }
    
    [HttpDelete]
    public async Task<IActionResult> ClearCartAsync()
    {
        await _service.ClearCartAsync();
        return Ok();
    }
}