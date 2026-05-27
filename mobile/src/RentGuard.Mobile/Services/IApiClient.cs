namespace RentGuard.Mobile.Services;

public interface IApiClient
{
    Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default);
}
