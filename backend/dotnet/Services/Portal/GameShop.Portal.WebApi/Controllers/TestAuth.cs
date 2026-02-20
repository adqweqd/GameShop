using AspNet.Security.OpenId.Steam;
using GameShop.Users.Bll.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    // 1. На этот адрес ты ставишь кнопку "Войти через Steam"
    [HttpGet("steam")]
    public IActionResult SteamLogin()
    {
        // Challenge отправляет пользователя на сайт Steam
        return Challenge(
            new AuthenticationProperties
            {
                // Куда Steam вернет пользователя после логина
                RedirectUri = "/auth/steam-callback" 
            },
            SteamAuthenticationDefaults.AuthenticationScheme);
      //return Challenge(SteamAuthenticationDefaults.AuthenticationScheme);
    }

  //  // 2. Сюда Steam возвращает пользователя
  //  [HttpGet("steam-callback")]
  //  public async Task<IActionResult> SteamCallback(
  //      [FromServices] IUserService userService)
  //  {
  //      // Проверка: действительно ли Steam подтвердил вход
  //      if (User.Identity?.IsAuthenticated != true)
  //          return Unauthorized();
  //
  //      // Вытаскиваем SteamID из длинной строки
  //      var steamIdClaim = User.FindFirst(
  //          "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
  //      
  //      var steamId = steamIdClaim!.Value.Split('/').Last();
  //
  //      // ВАЖНО: Steam OpenID НЕ возвращает аватарку в Claims.
  //      // Чтобы получить аватарку, нужно делать отдельный запрос к Steam Web API (GetPlayerSummaries),
  //      // но для начала можно передать null или заглушку.
  //      
  //      var username = User.Identity.Name ?? "SteamUser";
  //
  //      // ВОТ ТУТ МЫ СОЗДАЕМ ИЛИ ОБНОВЛЯЕМ ЮЗЕРА (1 раз при входе)
  //      await userService.LoginOrRegisterAsync(steamId, username, null);
  //
  //      // Ответ на твой вопрос про Redirect:
  //      // Это переадресация пользователя на ГЛАВНУЮ страницу сайта после успешного входа.
  //      // "/" означает корень сайта (Home Page).
  //      return Redirect("/"); 
  //  }
    
    [HttpGet("steam-callback")]
    public async Task<IActionResult> SteamCallback([FromServices] IUserService userService)
    {
        // Проверка аутентификации
        if (User.Identity?.IsAuthenticated != true)
            return Unauthorized("Steam не подтвердил вход.");

        var steamIdClaim = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
        var steamId = steamIdClaim!.Value.Split('/').Last();
        var username = User.Identity.Name ?? "SteamUser";

        // Логика регистрации/входа
        var userDto = await userService.LoginOrRegisterAsync(steamId, username, null);

        // ВМЕСТО Redirect("/") ВОЗВРАЩАЕМ ТЕКСТ С ДАННЫМИ
        return Ok(new 
        { 
            Message = "Успешная авторизация!", 
            User = userDto,
            SteamId = steamId,
            InternalId = userDto.Id // Или как у тебя поле называется в DTO
        });
    }
    [HttpGet("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/");
    }
}