using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using RentGuard.Domain.Interfaces;

namespace RentGuard.Infrastructure.Services;

/// <summary>
/// Extracts current user context from HTTP request claims.
/// Used for audit trail and authorization checks.
/// </summary>
public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly ClaimsPrincipal? _user = httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var id = _user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(id, out var guid) ? guid : null;
        }
    }

    public string? UserName => _user?.FindFirstValue(ClaimTypes.Name);

    public string? Email => _user?.FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated => _user?.Identity?.IsAuthenticated ?? false;

    public IEnumerable<string> Roles =>
        _user?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? [];
}
