using OrbanGabrielaLab7.Data;
using OrbanGabrielaLab7.Models;
namespace OrbanGabrielaLab7;
public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;
    int requestId;
    public ListEntryPage(ShoppingListDatabase database) { InitializeComponent(); this.database = database; }
    protected override async void OnAppearing() { base.OnAppearing(); await RefreshAsync(); }
    async Task RefreshAsync()
    {
        int current = ++requestId;
        string text = searchBar.Text?.Trim() ?? string.Empty;
        var lists = text.Length == 0 ? await database.GetShopListsAsync() : await database.SearchShopListsAsync(text);
        if (current == requestId) collectionView.ItemsSource = lists;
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
