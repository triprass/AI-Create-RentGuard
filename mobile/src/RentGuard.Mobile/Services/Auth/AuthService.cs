using RentGuard.Mobile.Services.Api;

namespace RentGuard.Mobile.Services.Auth;

/// <summary>
/// Authentication service handling login, logout, and token refresh.
/// Stores tokens in platform secure storage.
/// </summary>
public sealed class AuthService(
    IApiClient apiClient,
    ISecureStorageService secureStorage) : IAuthService
{
    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await secureStorage.GetAsync(AppConfig.StorageKeys.AccessToken);
        return !string.IsNullOrEmpty(token);
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        try
        {
            var request = new { Email = email, Password = password };
            var response = await apiClient.PostAsync<object, AuthApiResponse>(
                "auth/login", request);

            if (response?.Succeeded == true && response.Data is not null)
            {
                await secureStorage.SetAsync(AppConfig.StorageKeys.AccessToken, response.Data.AccessToken);
                await secureStorage.SetAsync(AppConfig.StorageKeys.RefreshToken, response.Data.RefreshToken);
                await secureStorage.SetAsync(AppConfig.StorageKeys.UserId, response.Data.User.Id.ToString());
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        await secureStorage.ClearAllAsync();
    }

    public async Task<bool> RefreshTokenAsync()
    {
        try
        {
            var refreshToken = await secureStorage.GetAsync(AppConfig.StorageKeys.RefreshToken);
            if (string.IsNullOrEmpty(refreshToken)) return false;

            var request = new { RefreshToken = refreshToken };
            var response = await apiClient.PostAsync<object, AuthApiResponse>(
                "auth/refresh", request);

            if (response?.Succeeded == true && response.Data is not null)
            {
                await secureStorage.SetAsync(AppConfig.StorageKeys.AccessToken, response.Data.AccessToken);
                await secureStorage.SetAsync(AppConfig.StorageKeys.RefreshToken, response.Data.RefreshToken);
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public async Task<string?> GetCurrentUserIdAsync() =>
        await secureStorage.GetAsync(AppConfig.StorageKeys.UserId);

    // Local DTO for auth response deserialization
    private sealed record AuthApiResponse(
        bool Succeeded,
        string Message,
        AuthData? Data);

    private sealed record AuthData(
        string AccessToken,
        string RefreshToken,
        UserInfo User);

    private sealed record UserInfo(Guid Id, string FullName, string Email, string Role);
}
