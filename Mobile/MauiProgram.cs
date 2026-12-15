using Microsoft.Extensions.Logging;
using OrbanGabrielaLab7.Data;
namespace OrbanGabrielaLab7;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(Constants.BaseAddress), Timeout = TimeSpan.FromSeconds(10) });
        builder.Services.AddSingleton<IShopListService, RestShopListService>();
        builder.Services.AddSingleton<ListEntryPage>();
        builder.Services.AddTransient<ListPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
