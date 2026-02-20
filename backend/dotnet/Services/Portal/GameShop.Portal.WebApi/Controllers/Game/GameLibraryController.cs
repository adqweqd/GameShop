using GameShop.Portal.Bll.Interfaces.Game;
using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Dto.Game.GameLibrary;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers.Game;

/// <summary>
///     Контроллер для работы с личной библиотекой пользователя.
///     Доступен только авторизованным пользователям.
/// </summary>
[ApiController]
[Authorize] 
[Route("library")]
public class GameLibraryController : ControllerBase
{
    private readonly IGameLibraryService _service;

    /// <summary>
    ///     Инициализирует новый экземпляр контроллера <see cref="GameLibraryController" />.
    /// </summary>
    /// <param name="service">Сервис библиотеки игр.</param>
    public GameLibraryController(IGameLibraryService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    /// <summary>
    ///     Получает список купленных игр текущего пользователя.
    /// </summary>
    /// <param name="request">Параметры пагинации и поиска внутри библиотеки.</param>
    /// <returns>Пагинированный список купленных игр.</returns>
    [HttpGet]
    public async Task<PaginatedList<GameLibraryDto>> GetLibraryAsync([FromQuery] GetLibraryRequest request)
    {
        return await _service.GetLibraryAsync(request);
    }

    /// <summary>
    ///     Проверяет факт владения конкретной игрой.
    /// </summary>
    [HttpGet("check/{gameId:int}")]
    public async Task<bool> HasGameAsync([FromRoute] int gameId)
    {
        return await _service.HasGameAsync(gameId);
    }
}