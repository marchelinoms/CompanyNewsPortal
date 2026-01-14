using CompanyNewsPortal.Web.Models;
using CompanyNewsPortal.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyNewsPortal.Web.Controllers.Api;

[ApiController]
[Route("api/news")]
public sealed class NewsApiController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsApiController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NewsListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        IReadOnlyList<NewsListItemDto> items = await _newsService.GetAllNews(cancellationToken);
        return Ok(items.Select(x => new
        {
            id = x.Id,
            title = x.Title,
            summary = x.Summary,
            publishDate = x.PublishDate?.ToString("yyyy-MM-dd")
        }));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        NewsItemDto? item = await _newsService.GetNewsById(id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            id = item.Id,
            title = item.Title,
            summary = item.Summary,
            publishDate = item.PublishDate?.ToString("yyyy-MM-dd")
        });
    }
}
