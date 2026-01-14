using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Core.Web;

namespace CompanyNewsPortal.Web.Services;

public sealed class UmbracoNewsDataSource : INewsDataSource
{
    private const string NewsContentTypeAlias = "news";
    private const string TitlePropertyAlias = "title";
    private const string SummaryPropertyAlias = "summary";
    private const string ContentPropertyAlias = "content";
    private const string PublishDatePropertyAlias = "publishedDate";
    private const string IsFeaturePropertyAlias = "isFeature";

    private readonly IUmbracoContextFactory _umbracoContextFactory;

    public UmbracoNewsDataSource(IUmbracoContextFactory umbracoContextFactory)
    {
        _umbracoContextFactory = umbracoContextFactory;
    }

    public Task<IReadOnlyList<NewsData>> GetAll(CancellationToken cancellationToken = default)
    {
        using var contextRef = _umbracoContextFactory.EnsureUmbracoContext();
        var contentCache = contextRef.UmbracoContext.Content;

        if (contentCache is null)
        {
            return Task.FromResult<IReadOnlyList<NewsData>>(Array.Empty<NewsData>());
        }

        var data = contentCache
            .GetAtRoot()
            .SelectMany(root => root.DescendantsOrSelfOfType(NewsContentTypeAlias))
            .Select(MapToData)
            .ToList();

        return Task.FromResult<IReadOnlyList<NewsData>>(data);
    }

    public Task<NewsData?> GetById(int id, CancellationToken cancellationToken = default)
    {
        using var contextRef = _umbracoContextFactory.EnsureUmbracoContext();
        var contentCache = contextRef.UmbracoContext.Content;

        if (contentCache is null)
        {
            return Task.FromResult<NewsData?>(null);
        }

        var content = contentCache.GetById(id);
        if (content is null || !content.ContentType.Alias.Equals(NewsContentTypeAlias, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<NewsData?>(null);
        }

        return Task.FromResult<NewsData?>(MapToData(content));
    }

    private static NewsData MapToData(Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent content)
    {
        string title = content.Value<string>(TitlePropertyAlias) ?? content.Name() ?? string.Empty;
        string summary = content.Value<string>(SummaryPropertyAlias) ?? string.Empty;
        DateTime? publishDate = content.Value<DateTime?>(PublishDatePropertyAlias);
        bool isFeature = content.Value<bool?>(IsFeaturePropertyAlias) ?? false;

        var htmlEncoded = content.Value<IHtmlEncodedString>(ContentPropertyAlias);
        string contentHtml = htmlEncoded?.ToString() ?? string.Empty;

        return new NewsData(
            content.Id,
            title,
            summary,
            publishDate,
            contentHtml,
            isFeature
        );
    }
}
