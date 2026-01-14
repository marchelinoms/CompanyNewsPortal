using CompanyNewsPortal.Web.Models;
using CompanyNewsPortal.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyNewsPortal.Web.Controllers;

[Route("news")]
public sealed class NewsController : Controller
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        IReadOnlyList<NewsListItemDto> items = await _newsService.GetAllNews(cancellationToken);
        var model = new NewsIndexViewModel { Items = items };
        return View(model);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        NewsItemDto? item = await _newsService.GetNewsById(id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        var model = new NewsDetailViewModel { Item = item };
        return View(model);
    }

    [HttpGet("~/news-react")]
    public IActionResult React()
    {
        return View("React");
    }
}
