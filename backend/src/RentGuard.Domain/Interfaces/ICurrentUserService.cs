namespace RentGuard.Domain.Interfaces;

/// <summary>
/// Provides access to the currently authenticated user context.
/// Used for audit trail population.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? UserName { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
}
