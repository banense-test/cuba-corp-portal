using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CubaCorpPortal.Platform;

public static class PlatformServiceCollectionExtensions
{
    /// <summary>
    /// Wires COMP-007 Access Guard, COMP-008 Portal Data Store and COMP-009 Corporate Clock.
    /// </summary>
    public static IServiceCollection AddPortalPlatform(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("Portal");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "ConnectionStrings:Portal is required: PostgreSQL 18 on the estate (NFR-004).");

        services.AddSingleton<ICorporateClock, CorporateClock>();
        services.AddSingleton<IPortalStore>(_ => new PortalDataStore(connectionString));
        services.AddScoped<IClockingDayStore, ClockingDayStore>();

        var claims = new SessionClaimsOptions();
        configuration.GetSection("Authentication:Session").Bind(claims);
        services.AddSingleton(claims);
        services.AddHttpContextAccessor();
        services.AddScoped<ISessionIdentity, SessionIdentityProvider>();

        return services;
    }
}
