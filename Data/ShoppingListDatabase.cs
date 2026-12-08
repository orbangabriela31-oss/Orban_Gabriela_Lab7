using SQLite;
using OrbanGabrielaLab7.Models;
namespace OrbanGabrielaLab7.Data;
public class ShoppingListDatabase
{
    readonly SQLiteAsyncConnection database = new(Constants.DatabasePath, Constants.Flags);
    readonly SemaphoreSlim initLock = new(1, 1);
    bool initialized;
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        await initLock.WaitAsync();
        try { if (!initialized) { await database.CreateTableAsync<ShopList>(); initialized = true; } }
        finally { initLock.Release(); }
        return database;
    }
    public async Task<List<ShopList>> GetShopListsAsync() => await (await GetConnectionAsync()).Table<ShopList>().OrderByDescending(s => s.Date).ToListAsync();
    public async Task<List<ShopList>> SearchShopListsAsync(string text) => await (await GetConnectionAsync()).Table<ShopList>().Where(s => s.Description.Contains(text)).OrderByDescending(s => s.Date).ToListAsync();
    public async Task<ShopList?> GetShopListAsync(int id) => await (await GetConnectionAsync()).Table<ShopList>().Where(s => s.ID == id).FirstOrDefaultAsync();
    public async Task<int> SaveShopListAsync(ShopList list) => list.ID == 0 ? await (await GetConnectionAsync()).InsertAsync(list) : await (await GetConnectionAsync()).UpdateAsync(list);
    public async Task<int> DeleteShopListAsync(ShopList list) => await (await GetConnectionAsync()).DeleteAsync(list);
}
