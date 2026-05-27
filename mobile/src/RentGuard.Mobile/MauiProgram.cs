using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace RentGuard.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { });

        builder.Services.AddSingleton<Services.IApiClient, Services.ApiClient>();
        builder.Services.AddSingleton<Services.ISecureStorageService, Services.SecureStorageService>();
        builder.Services.AddSingleton<ViewModels.BaseViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
