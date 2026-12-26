using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CubaCorpPortal.Directory;

public static class DirectoryServiceCollectionExtensions
{
    public static IServiceCollection AddPortalDirectory(this IServiceCollection services, IConfiguration configuration)
    {
        var options = new LdapOptions();
        configuration.GetSection("Ldap").Bind(options);

        if (options.IsConfigured)
            services.AddSingleton<IPersonDirectory>(new LdapPersonDirectory(options));
        else
            services.AddSingleton<IPersonDirectory, UnavailablePersonDirectory>();

        services.AddScoped<ICategoryLinkStore, CategoryLinkRepository>();
        services.AddScoped<ICategoryLink, CategoryLinkStore>();
        services.AddScoped<IPersonLookup, DirectoryQueryService>();

        return services;
    }
}
