using EfCore.AuditTrail.Abstractions;
using EfCore.AuditTrail.Infrastructure;
using EfCore.AuditTrail.Interceptors;
using Microsoft.Extensions.DependencyInjection;

namespace EfCore.AuditTrail.Extensions;

/// <summary>
/// Extension methods for IServiceCollection to integrate audit trail.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the audit trail services and configures the interceptor.
    /// Call this in Program.cs BEFORE AddDbContext().
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional configuration action for AuditTrailOptions.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAuditTrail(
        this IServiceCollection services,
        Action<AuditTrailOptions>? configure = null
    )
    {
        ArgumentNullException.ThrowIfNull(services);

        // Register HttpContextAccessor for web contexts
        services.AddHttpContextAccessor();

        // Register the current user provider (resolves from HttpContext by default)
        services.AddScoped<ICurrentUserProvider, HttpContextUserProvider>();

        // Register the audit interceptor
        services.AddScoped<AuditSaveChangesInterceptor>();

        // Register options if provided
        if (configure != null)
        {
            var options = new AuditTrailOptions();
            configure(options);
            services.AddSingleton(options);
        }

        return services;
    }
}
