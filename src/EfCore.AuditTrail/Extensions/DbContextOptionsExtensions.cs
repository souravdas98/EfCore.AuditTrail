using Microsoft.EntityFrameworkCore;

namespace EfCore.AuditTrail.Extensions;

/// <summary>
/// Options for configuring the audit trail behavior.
/// </summary>
public class AuditTrailOptions
{
    /// <summary>
    /// System user name to use when no user is available. Defaults to "system".
    /// </summary>
    public string SystemUserName { get; set; } = "system";

    /// <summary>
    /// Enable soft-delete support via [SoftDelete] attribute. Defaults to true.
    /// </summary>
    public bool EnableSoftDelete { get; set; } = true;

    /// <summary>
    /// Store the client IP address in audit logs. Defaults to false.
    /// </summary>
    public bool StoreIpAddress { get; set; } = false;

    /// <summary>
    /// Name of the AuditLogs table. Defaults to "AuditLogs".
    /// </summary>
    public string AuditTableName { get; set; } = "AuditLogs";
}

/// <summary>
/// Extension methods for DbContextOptions to enable audit trail.
/// </summary>
public static class DbContextOptionsBuilderExtensions
{
    /// <summary>
    /// Enables automatic audit stamping and change-log recording.
    /// Use this when you're NOT using the service collection extension (e.g., non-web contexts).
    /// </summary>
    /// <param name="builder">The DbContextOptionsBuilder instance.</param>
    /// <param name="configure">Optional configuration action for AuditTrailOptions.</param>
    /// <returns>The builder for chaining.</returns>
    public static DbContextOptionsBuilder AddAuditTrail(
        this DbContextOptionsBuilder builder,
        Action<AuditTrailOptions>? configure = null
    )
    {
        ArgumentNullException.ThrowIfNull(builder);

        var options = new AuditTrailOptions();
        configure?.Invoke(options);

        var userProvider = new EfCore.AuditTrail.Infrastructure.StaticUserProvider(
            options.SystemUserName
        );
        var interceptor = new EfCore.AuditTrail.Interceptors.AuditSaveChangesInterceptor(
            userProvider
        );

        builder.AddInterceptors(interceptor);

        return builder;
    }

    /// <summary>
    /// Enables automatic audit stamping and change-log recording.
    /// This overload is used when called on a generic DbContextOptionsBuilder&lt;T&gt;.
    /// </summary>
    public static DbContextOptionsBuilder<T> AddAuditTrail<T>(
        this DbContextOptionsBuilder<T> builder,
        Action<AuditTrailOptions>? configure = null
    )
        where T : DbContext
    {
        ArgumentNullException.ThrowIfNull(builder);

        var options = new AuditTrailOptions();
        configure?.Invoke(options);

        var userProvider = new EfCore.AuditTrail.Infrastructure.StaticUserProvider(
            options.SystemUserName
        );
        var interceptor = new EfCore.AuditTrail.Interceptors.AuditSaveChangesInterceptor(
            userProvider
        );

        builder.AddInterceptors(interceptor);

        return builder;
    }
}
