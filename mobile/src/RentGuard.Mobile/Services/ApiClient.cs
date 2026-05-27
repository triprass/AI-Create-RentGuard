using System.Net.Http.Json;

namespace RentGuard.Mobile.Services;

public class ApiClient(HttpClient httpClient) : IApiClient
{
    public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<T>(endpoint, cancellationToken);
    }
}
