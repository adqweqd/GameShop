using GameShop.Portal.Bll.Interfaces.Genre;
using GameShop.Portal.SharedContracts.Dto.Genre;
using GameShop.Portal.SharedContracts.Requests.Genres;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers.Genre;

[ApiController]
[Route("genres")]
public class GenreController : ControllerBase
{
    private readonly IGenreService _service;

    public GenreController(IGenreService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }
    
    [HttpGet]
    public async Task<IList<GenreDto>> GetAllGenreAsync()
    {
        return await _service.GetAllGenreAsync();
    }

    [HttpPost]
    public async Task<GenreDto> CreateGenreAsync([FromBody] CreateGenreRequest request)
    {
        return await _service.CreateGenreAsync(request);
    }
}