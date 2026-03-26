using System.Security.Claims;
using EfCore.AuditTrail.Abstractions;
using Microsoft.AspNetCore.Http;

namespace EfCore.AuditTrail.Infrastructure;

/// <summary>
/// Default implementation of ICurrentUserProvider for web applications.
/// Reads user identity from HttpContext claims.
/// </summary>
internal sealed class HttpContextUserProvider : ICurrentUserProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextUserProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor =
            httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    }

    /// <summary>
    /// Extracts the current user from HttpContext claims.
    /// </summary>
    public AuditUser? GetCurrentUser()
    {
        var claims = _httpContextAccessor.HttpContext?.User;
        if (claims?.Identity?.IsAuthenticated != true)
            return null;

        var userId = claims.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
        var userName = claims.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";

        return new AuditUser(userId, userName);
    }
}
