using GameShop.Portal.Bll.Interfaces.Game;
using GameShop.Portal.SharedContracts.Dto.Game;
using GameShop.Portal.SharedContracts.Requests.Games;
using GameShop.SharedContracts.Common;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers.Game;

/// <summary>
///     Контроллер для работы с каталогом игр (Витрина).
///     Предоставляет методы для просмотра списка игр, новинок, лидеров продаж и детальной информации.
///     Доступен для всех пользователей (включая гостей).
/// </summary>
/// 
[ApiController]
[Route("games")]
public class GameController : ControllerBase
{
    private readonly IGameService _service;

    /// <summary>
    ///     Инициализирует новый экземпляр контроллера <see cref="GameController" />.
    /// </summary>
    /// <param name="service">Сервис для работы с витриной игр.</param>
    public GameController(IGameService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    /// <summary>
    ///     Возвращает основную страницу каталога с применением фильтров.
    ///     Используется при поиске, фильтрации по жанрам, ценам и т.д.
    /// </summary>
    /// <param name="request">Модель запроса с фильтрами (жанры, цена, поиск) и пагинацией.</param>
    /// <returns>Пагинированный список игр <see cref="GameShortDto" />.</returns>
    [HttpGet]
    public async Task<PaginatedList<GameShortDto>> GetCatalogAsync([FromQuery] GetGameRequest request)
    {
        return await _service.GetCatalogAsync(request);
    }

    /// <summary>
    ///     Возвращает список "Новинки" (отсортированные по дате релиза).
    /// </summary>
    /// <returns>Список новых игр.</returns>
    [HttpGet("new")]
    public async Task<PaginatedList<GameShortDto>> GetNewArrivalsAsync([FromQuery] GetQueryGameRequest request)
    {
        return await _service.GetNewArrivalsAsync(request);
    }

    /// <summary>
    ///     Возвращает список "Лидеры продаж" (отсортированные по популярности).
    /// </summary>
    /// <returns>Список популярных игр.</returns>
    [HttpGet("best-sellers")]
    public async Task<PaginatedList<GameShortDto>> GetBestSellersAsync([FromQuery] GetQueryGameRequest request)

{
        return await _service.GetBestSellersAsync(request);
    }

    /// <summary>
    ///     Возвращает полную детальную информацию об игре по её идентификатору.
    ///     Включает описание, системные требования, жанры и медиа.
    /// </summary>
    /// <param name="id">Идентификатор игры.</param>
    /// <returns>Объект <see cref="GameDetailsDto" />.</returns>
    [HttpGet("{id:int}")]
    public async Task<GameDetailsDto> GetDetailsAsync([FromRoute] int id)
    {
        return await _service.GetDetailsAsync(id);
    }

    [HttpPost]
    public async Task<GameDetailsDto> CreateAsync([FromBody] CreateGameRequest request)
    {
        return await _service.CreateAsync(request);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> SoftDeleteAsync([FromRoute] int id)
    {
        await _service.SoftDeleteAsync(id);
        return Ok();
    }
    
    [HttpDelete("{id:int}/hard")]
    public async Task<ActionResult> HardDeleteAsync([FromRoute] int id)
    {
        await _service.HardDeleteAsync(id);
        return Ok();
    }
    
    [HttpPatch("{id:int}/restore")]
    public async Task<ActionResult> RestoreAsync([FromRoute] int id)
    {
        await _service.RestoreAsync(id);
        return Ok();
    }
    
}