using System.Globalization;
using System.Net;
using OrbanGabrielaLab7.Data;
using OrbanGabrielaLab7.Models;
namespace OrbanGabrielaLab7;
public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;
    public ListPage(IShopListService service) { InitializeComponent(); this.service = service; }
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var original = query.TryGetValue("ShopList", out var value) && value is ShopList list ? list : new ShopList();
        BindingContext = new ShopList { ID = original.ID, Description = original.Description, Date = original.Date, Budget = original.Budget };
        budgetEntry.Text = original.Budget > 0 ? original.Budget.Value.ToString(CultureInfo.CurrentCulture) : string.Empty;
    }
    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var list = (ShopList)BindingContext;
        if (string.IsNullOrWhiteSpace(list.Description)) { await DisplayAlertAsync("Date incomplete", "Introduceți descrierea listei de cumpărături.", "OK"); return; }
        string input = (budgetEntry.Text ?? "").Trim();
        if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.CurrentCulture, out decimal budget) &&
            !decimal.TryParse(input.Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out budget) || budget < 0.01m || budget > 9999999999999999.99m || decimal.Round(budget, 2) != budget)
        { await DisplayAlertAsync("Buget invalid", "Introduceți un buget pozitiv cu maximum două zecimale.", "OK"); return; }
        list.Description = list.Description.Trim(); list.Budget = budget; list.Date = DateTime.Now;
        try
        {
            await service.SaveShopListAsync(list);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            await DisplayAlertAsync("Descriere duplicată", ex.Message, "OK");
            return;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            await DisplayAlertAsync("Eroare", "Lista nu a putut fi salvată. Verificați serviciul web.", "OK");
            return;
        }
        await Shell.Current.GoToAsync("..");
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var list = (ShopList)BindingContext;
        if (list.ID != 0)
        {
            if (!await DisplayAlertAsync("Confirmare", $"Ștergeți lista „{list.Description}”?", "Da", "Nu")) return;
            try { await service.DeleteShopListAsync(list); }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
            {
                await DisplayAlertAsync("Eroare", "Lista nu a putut fi ștearsă. Verificați serviciul web.", "OK");
                return;
            }
        }
        await Shell.Current.GoToAsync("..");
    }
}
