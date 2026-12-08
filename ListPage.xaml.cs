using System.Globalization;
using SQLite;
using OrbanGabrielaLab7.Data;
using OrbanGabrielaLab7.Models;
namespace OrbanGabrielaLab7;
public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;
    public ListPage(ShoppingListDatabase database) { InitializeComponent(); this.database = database; }
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var original = query.TryGetValue("ShopList", out var value) && value is ShopList list ? list : new ShopList();
        BindingContext = new ShopList { ID = original.ID, Description = original.Description, Date = original.Date, Budget = original.Budget };
        budgetEntry.Text = original.Budget > 0 ? original.Budget.ToString(CultureInfo.CurrentCulture) : string.Empty;
    }
    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var list = (ShopList)BindingContext;
        if (string.IsNullOrWhiteSpace(list.Description)) { await DisplayAlertAsync("Date incomplete", "Introduceți descrierea listei de cumpărături.", "OK"); return; }
        string input = (budgetEntry.Text ?? "").Trim();
        if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.CurrentCulture, out decimal budget) &&
            !decimal.TryParse(input.Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out budget) || budget <= 0)
        { await DisplayAlertAsync("Buget invalid", "Introduceți un buget numeric pozitiv.", "OK"); return; }
        list.Description = list.Description.Trim(); list.Budget = budget; list.Date = DateTime.Now;
        try { await database.SaveShopListAsync(list); await Shell.Current.GoToAsync(".."); }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint) { await DisplayAlertAsync("Eroare", "Există deja o listă cu această descriere.", "OK"); }
        catch (SQLiteException) { await DisplayAlertAsync("Eroare", "Lista nu a putut fi salvată în baza de date.", "OK"); }
    }
    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var list = (ShopList)BindingContext;
        if (list.ID != 0) { if (!await DisplayAlertAsync("Confirmare", $"Ștergeți lista „{list.Description}”?", "Da", "Nu")) return; await database.DeleteShopListAsync(list); }
        await Shell.Current.GoToAsync("..");
    }
}
