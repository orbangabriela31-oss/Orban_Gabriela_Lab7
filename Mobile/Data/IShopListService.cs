using OrbanGabrielaLab7.Models;

namespace OrbanGabrielaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task<List<ShopList>> SearchShopListsAsync(string text);
    Task SaveShopListAsync(ShopList list);
    Task DeleteShopListAsync(ShopList list);
}
