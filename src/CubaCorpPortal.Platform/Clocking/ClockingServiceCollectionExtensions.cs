using Microsoft.Extensions.DependencyInjection;

namespace CubaCorpPortal.Clocking;

public static class ClockingServiceCollectionExtensions
{
    public static IServiceCollection AddPortalClocking(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IClockDay, ClockingService>();
        services.AddScoped<IMonthReport, MonthReportService>();

        return services;
    }
}
