namespace RentGuard.Mobile.Services.Auth;

public interface IAuthService
{
    Task<bool> IsAuthenticatedAsync();
    Task<bool> LoginAsync(string email, string password);
    Task LogoutAsync();
    Task<bool> RefreshTokenAsync();
    Task<string?> GetCurrentUserIdAsync();
}
