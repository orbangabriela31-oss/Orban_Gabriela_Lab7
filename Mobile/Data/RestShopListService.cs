using System.Net;
using System.Net.Http.Json;
using OrbanGabrielaLab7.Models;

namespace OrbanGabrielaLab7.Data;

public class RestShopListService(HttpClient client) : IShopListService
{
    const string Route = "api/shoplists";

    public Task<List<ShopList>> GetShopListsAsync() => ReadAsync(Route);

    public Task<List<ShopList>> SearchShopListsAsync(string text) =>
        ReadAsync($"{Route}/search?text={Uri.EscapeDataString(text)}");

    async Task<List<ShopList>> ReadAsync(string url) =>
        await client.GetFromJsonAsync<List<ShopList>>(url) ?? [];

    public async Task SaveShopListAsync(ShopList list)
    {
        using var response = list.ID == 0
            ? await client.PostAsJsonAsync(Route, list)
            : await client.PutAsJsonAsync($"{Route}/{list.ID}", list);
        if (response.StatusCode == HttpStatusCode.Conflict)
            throw new HttpRequestException("Există deja o listă cu această descriere.", null, response.StatusCode);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteShopListAsync(ShopList list)
    {
        using var response = await client.DeleteAsync($"{Route}/{list.ID}");
        response.EnsureSuccessStatusCode();
    }
}
