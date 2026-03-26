using EfCore.AuditTrail.Abstractions;

namespace EfCore.AuditTrail.Infrastructure;

/// <summary>
/// Simple ICurrentUserProvider implementation that returns a fixed system user.
/// Used when no HTTP context is available.
/// </summary>
internal sealed class StaticUserProvider : ICurrentUserProvider
{
    private readonly string _systemUserName;

    public StaticUserProvider(string systemUserName = "system")
    {
        _systemUserName = systemUserName ?? throw new ArgumentNullException(nameof(systemUserName));
    }

    public AuditUser? GetCurrentUser() => new AuditUser("system", _systemUserName);
}
