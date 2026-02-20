using GameShop.Portal.Bll.Interfaces.Comment;
using GameShop.Portal.SharedContracts.Dto.Comment;
using GameShop.Portal.SharedContracts.Requests.Comments;
using GameShop.Portal.SharedContracts.Requests.Comments.Comment;
using GameShop.SharedContracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameShop.Portal.WebApi.Controllers.Comment;

[ApiController]
[Route("comments")]
public class CommentController : ControllerBase
{
    private readonly ICommentService _service;

    public CommentController(ICommentService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получить комментарии к игре и ответам.
    /// </summary>
    [HttpGet]
    public async Task<PaginatedList<CommentDto>> GetListAsync([FromQuery] GetCommentsRequest request)
    {
        return await _service.GetCommentsAsync(request);
    }

  
    /// <summary>
    /// Оставить комментарий или отзыв.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<CommentDto> CreateAsync([FromBody] CreateCommentRequest request)
    {
        return await _service.CreateCommentAsync(request);
    }

    /// <summary>
    /// Редактировать комментарий.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<CommentDto> UpdateAsync([FromRoute] int id, [FromBody] UpdateCommentRequest request)
    {
        return await _service.UpdateAsync(id, request);
    }

    /// <summary>
    /// Проголосовать (Лайк/Дизлайк).
    /// </summary>
    [HttpPost("vote")]
    [Authorize]
    public async Task<IActionResult> VoteAsync([FromBody] VoteCommentRequest request)
    {
        await _service.VoteAsync(request);
        return Ok();
    }
}