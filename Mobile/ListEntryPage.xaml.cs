using OrbanGabrielaLab7.Data;
using OrbanGabrielaLab7.Models;
namespace OrbanGabrielaLab7;
public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    int requestId;
    public ListEntryPage(IShopListService service) { InitializeComponent(); this.service = service; }
    protected override async void OnAppearing() { base.OnAppearing(); await RefreshAsync(); }
    async Task RefreshAsync()
    {
        int current = ++requestId;
        string text = searchBar.Text?.Trim() ?? string.Empty;
        try
        {
            if (Connectivity.Current.NetworkAccess == NetworkAccess.None)
                throw new HttpRequestException();
            var lists = text.Length == 0
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
            if (current == requestId) collectionView.ItemsSource = lists;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            if (current == requestId)
                await DisplayAlertAsync("Eroare", "Nu pot încărca listele. Verificați conexiunea și serviciul web.", "OK");
        }
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try { await RefreshAsync(); }
        finally { refreshView.IsRefreshing = false; }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e) => await RefreshAsync();
    async void OnShopListAddedClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object> { ["ShopList"] = new ShopList() });
    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList list) return;
        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object> { ["ShopList"] = list });
    }
}
