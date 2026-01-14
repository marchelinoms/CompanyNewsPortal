using CompanyNewsPortal.Web.Models;

namespace CompanyNewsPortal.Web.Services;

public sealed class NewsService : INewsService
{
    public NewsService(INewsDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    private readonly INewsDataSource _dataSource;

    public Task<IReadOnlyList<NewsListItemDto>> GetAllNews(CancellationToken cancellationToken = default)
    {
        return GetAllNewsInternal(cancellationToken);
    }

    public Task<NewsItemDto?> GetNewsById(int id, CancellationToken cancellationToken = default)
    {
        return GetNewsByIdInternal(id, cancellationToken);
    }

    private async Task<IReadOnlyList<NewsListItemDto>> GetAllNewsInternal(CancellationToken cancellationToken)
    {
        IReadOnlyList<NewsData> data = await _dataSource.GetAll(cancellationToken);

        return data
            .Select(MapToListItem)
            .OrderByDescending(x => x.PublishDate)
            .ThenByDescending(x => x.Id)
            .ToList();
    }

    private async Task<NewsItemDto?> GetNewsByIdInternal(int id, CancellationToken cancellationToken)
    {
        NewsData? data = await _dataSource.GetById(id, cancellationToken);

        if (data is null)
        {
            return null;
        }

        return new NewsItemDto
        {
            Id = data.Id,
            Title = data.Title,
            Summary = data.Summary,
            PublishDate = data.PublishDate,
            ContentHtml = data.ContentHtml,
            IsFeature = data.IsFeature
        };
    }

    private static NewsListItemDto MapToListItem(NewsData data) => new()
    {
        Id = data.Id,
        Title = data.Title,
        Summary = data.Summary,
        PublishDate = data.PublishDate
    };
}
