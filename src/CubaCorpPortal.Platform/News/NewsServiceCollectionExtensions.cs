using Microsoft.Extensions.DependencyInjection;

namespace CubaCorpPortal.News;

public static class NewsServiceCollectionExtensions
{
    public static IServiceCollection AddPortalNews(this IServiceCollection services)
    {
        services.AddScoped<INewsStore, NewsStore>();
        services.AddScoped<INewsFeed, NewsFeedService>();
        services.AddScoped<INewsEditorial, NewsEditorialService>();
        return services;
    }
}
