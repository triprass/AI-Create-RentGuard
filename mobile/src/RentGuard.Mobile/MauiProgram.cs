using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using RentGuard.Mobile.Features.Auth.ViewModels;
using RentGuard.Mobile.Features.Auth.Views;
using RentGuard.Mobile.Features.Dashboard.ViewModels;
using RentGuard.Mobile.Features.Dashboard.Views;
using RentGuard.Mobile.Services.Api;
using RentGuard.Mobile.Services.Auth;
using RentGuard.Mobile.Services.Local;

namespace RentGuard.Mobile;

/// <summary>
/// MAUI application entry point.
/// Configures DI, services, and Shell navigation.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                fonts.AddFont("Poppins-Medium.ttf", "PoppinsMedium");
                fonts.AddFont("Poppins-SemiBold.ttf", "PoppinsSemiBold");
                fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
                fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                fonts.AddFont("Inter-Medium.ttf", "InterMedium");
            });

        // ─── Services ─────────────────────────────────────────────────────────
        builder.Services.AddSingleton<ISecureStorageService, SecureStorageService>();
        builder.Services.AddSingleton<ILocalDatabaseService, LocalDatabaseService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();

        // HTTP Client
        builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
        {
            client.BaseAddress = new Uri(AppConfig.ApiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("X-App-Version", AppConfig.AppVersion);
        });

        // ─── ViewModels ───────────────────────────────────────────────────────
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();

        // ─── Views ────────────────────────────────────────────────────────────
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
