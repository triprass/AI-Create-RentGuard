namespace RentGuard.Mobile.Services.Auth;

/// <summary>
/// MAUI SecureStorage wrapper.
/// Uses platform Keychain (iOS) / Keystore (Android) under the hood.
/// </summary>
public sealed class SecureStorageService : ISecureStorageService
{
    public async Task<string?> GetAsync(string key)
    {
        try
        {
            return await SecureStorage.Default.GetAsync(key);
        }
        catch
        {
            return null;
        }
    }

    public async Task SetAsync(string key, string value)
    {
        try
        {
            await SecureStorage.Default.SetAsync(key, value);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to store secure value for key '{key}'.", ex);
        }
    }

    public Task RemoveAsync(string key)
    {
        SecureStorage.Default.Remove(key);
        return Task.CompletedTask;
    }

    public Task ClearAllAsync()
    {
        SecureStorage.Default.RemoveAll();
        return Task.CompletedTask;
    }
}
