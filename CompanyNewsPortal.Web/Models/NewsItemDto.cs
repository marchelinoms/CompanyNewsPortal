namespace CompanyNewsPortal.Web.Models;

public sealed class NewsItemDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public DateTime? PublishDate { get; init; }
    public string ContentHtml { get; init; } = string.Empty;
    public bool IsFeature { get; init; }
}
