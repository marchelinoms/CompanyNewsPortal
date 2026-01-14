using CompanyNewsPortal.Web.Services;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace CompanyNewsPortal.Web.Composers;

public sealed class NewsComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddScoped<INewsDataSource, UmbracoNewsDataSource>();
        builder.Services.AddScoped<INewsService, NewsService>();
        builder.Services.AddSingleton<IViteManifestService, ViteManifestService>();
    }
}
