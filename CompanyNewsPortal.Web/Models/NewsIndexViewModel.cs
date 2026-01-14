namespace CompanyNewsPortal.Web.Models;

public sealed class NewsIndexViewModel
{
    public required IReadOnlyList<NewsListItemDto> Items { get; init; }
}
