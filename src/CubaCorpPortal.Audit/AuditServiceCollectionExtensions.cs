using Microsoft.Extensions.DependencyInjection;

namespace CubaCorpPortal.Audit;

public static class AuditServiceCollectionExtensions
{
    public static IServiceCollection AddPortalAudit(this IServiceCollection services)
    {
        services.AddScoped<IAuditStore, AuditStore>();
        services.AddScoped<IAuditedWrite, AuditedWriteService>();
        return services;
    }
}
