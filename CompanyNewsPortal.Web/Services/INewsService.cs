using CompanyNewsPortal.Web.Models;

namespace CompanyNewsPortal.Web.Services;

public interface INewsService
{
    Task<IReadOnlyList<NewsListItemDto>> GetAllNews(CancellationToken cancellationToken = default);
    Task<NewsItemDto?> GetNewsById(int id, CancellationToken cancellationToken = default);
}
