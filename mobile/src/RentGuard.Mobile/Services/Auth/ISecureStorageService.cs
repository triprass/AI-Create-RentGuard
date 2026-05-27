namespace RentGuard.Mobile.Services.Auth;

/// <summary>
/// Secure storage abstraction for sensitive data (tokens, credentials).
/// Wraps platform-specific secure storage (Keychain/Keystore).
/// </summary>
public interface ISecureStorageService
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value);
    Task RemoveAsync(string key);
    Task ClearAllAsync();
}
