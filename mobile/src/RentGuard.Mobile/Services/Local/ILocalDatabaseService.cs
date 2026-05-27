namespace RentGuard.Mobile.Services.Local;

/// <summary>
/// Local SQLite database service for offline-first support.
/// </summary>
public interface ILocalDatabaseService
{
    Task InitializeAsync();
    Task<List<T>> GetAllAsync<T>() where T : new();
    Task<T?> GetByIdAsync<T>(int id) where T : new();
    Task<int> InsertAsync<T>(T item);
    Task<int> UpdateAsync<T>(T item);
    Task<int> DeleteAsync<T>(T item);
    Task<int> InsertOrReplaceAsync<T>(T item);
}
