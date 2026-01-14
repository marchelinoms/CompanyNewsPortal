namespace CompanyNewsPortal.Web.Services;

public interface INewsDataSource
{
    Task<IReadOnlyList<NewsData>> GetAll(CancellationToken cancellationToken = default);
    Task<NewsData?> GetById(int id, CancellationToken cancellationToken = default);
}

public sealed record NewsData(
    int Id,
    string Title,
    string Summary,
    DateTime? PublishDate,
    string ContentHtml,
    bool IsFeature
);
