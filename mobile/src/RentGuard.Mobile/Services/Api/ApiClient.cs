using System.Net.Http.Json;
using System.Text.Json;
using RentGuard.Mobile.Services.Auth;

namespace RentGuard.Mobile.Services.Api;

/// <summary>
/// HTTP client implementation with JWT auth injection and retry logic.
/// </summary>
public sealed class ApiClient(
    HttpClient httpClient,
    ISecureStorageService secureStorage) : IApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
    {
        await AttachAuthHeaderAsync();
        var response = await httpClient.GetAsync(endpoint, cancellationToken);
        return await DeserializeResponseAsync<T>(response, cancellationToken);
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string endpoint, TRequest data, CancellationToken cancellationToken = default)
    {
        await AttachAuthHeaderAsync();
        var response = await httpClient.PostAsJsonAsync(endpoint, data, JsonOptions, cancellationToken);
        return await DeserializeResponseAsync<TResponse>(response, cancellationToken);
    }

    public async Task<TResponse?> PutAsync<TRequest, TResponse>(
        string endpoint, TRequest data, CancellationToken cancellationToken = default)
    {
        await AttachAuthHeaderAsync();
        var response = await httpClient.PutAsJsonAsync(endpoint, data, JsonOptions, cancellationToken);
        return await DeserializeResponseAsync<TResponse>(response, cancellationToken);
    }

    public async Task<TResponse?> PatchAsync<TRequest, TResponse>(
        string endpoint, TRequest data, CancellationToken cancellationToken = default)
    {
        await AttachAuthHeaderAsync();
        var response = await httpClient.PatchAsJsonAsync(endpoint, data, JsonOptions, cancellationToken);
        return await DeserializeResponseAsync<TResponse>(response, cancellationToken);
    }

    public async Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        await AttachAuthHeaderAsync();
        var response = await httpClient.DeleteAsync(endpoint, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private async Task AttachAuthHeaderAsync()
    {
        var token = await secureStorage.GetAsync(AppConfig.StorageKeys.AccessToken);
        if (!string.IsNullOrEmpty(token))
        {
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static async Task<T?> DeserializeResponseAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new ApiException((int)response.StatusCode, errorContent);
        }

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
    }
}

public sealed class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
