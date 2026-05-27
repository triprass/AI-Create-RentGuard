using RentGuard.Mobile.Services.Auth;

namespace RentGuard.Mobile;

/// <summary>
/// Application root. Handles startup navigation based on auth state.
/// </summary>
public partial class App : Application
{
    private readonly IAuthService _authService;

    public App(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override async void OnStart()
    {
        base.OnStart();
        await InitializeNavigationAsync();
    }

    private async Task InitializeNavigationAsync()
    {
        var isAuthenticated = await _authService.IsAuthenticatedAsync();

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (isAuthenticated)
                await Shell.Current.GoToAsync("//dashboard");
            else
                await Shell.Current.GoToAsync("//login");
        });
    }
}
