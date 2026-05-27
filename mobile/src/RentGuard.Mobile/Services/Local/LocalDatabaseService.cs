using SQLite;

namespace RentGuard.Mobile.Services.Local;

/// <summary>
/// SQLite local database for offline-first data persistence.
/// Supports sync queue for when connectivity is restored.
/// </summary>
public sealed class LocalDatabaseService : ILocalDatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null) return _database;

        await _initLock.WaitAsync();
        try
        {
            if (_database is not null) return _database;

            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                AppConfig.Database.FileName);

            _database = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            await InitializeAsync();
            return _database;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task InitializeAsync()
    {
        var db = _database ?? await GetDatabaseAsync();
        // Future: Create tables for offline entities
        // await db.CreateTableAsync<LocalTransaction>();
        // await db.CreateTableAsync<SyncQueue>();
        await Task.CompletedTask;
    }

    public async Task<List<T>> GetAllAsync<T>() where T : new()
    {
        var db = await GetDatabaseAsync();
        return await db.Table<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync<T>(int id) where T : new()
    {
        var db = await GetDatabaseAsync();
        return await db.FindAsync<T>(id);
    }

    public async Task<int> InsertAsync<T>(T item)
    {
        var db = await GetDatabaseAsync();
        return await db.InsertAsync(item);
    }

    public async Task<int> UpdateAsync<T>(T item)
    {
        var db = await GetDatabaseAsync();
        return await db.UpdateAsync(item);
    }

    public async Task<int> DeleteAsync<T>(T item)
    {
        var db = await GetDatabaseAsync();
        return await db.DeleteAsync(item);
    }

    public async Task<int> InsertOrReplaceAsync<T>(T item)
    {
        var db = await GetDatabaseAsync();
        return await db.InsertOrReplaceAsync(item);
    }
}
