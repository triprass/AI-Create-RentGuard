using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RentGuard.Mobile.Helpers;
using RentGuard.Mobile.Services.Auth;

namespace RentGuard.Mobile.Features.Dashboard.ViewModels;

/// <summary>
/// Dashboard ViewModel — financial summary and quick actions.
/// </summary>
public partial class DashboardViewModel(
    IAuthService authService) : BaseViewModel
{
    [ObservableProperty]
    private string _greeting = string.Empty;

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private decimal _totalRevenue;

    [ObservableProperty]
    private decimal _totalExpenses;

    [ObservableProperty]
    private decimal _netProfit;

    [ObservableProperty]
    private int _activeRentals;

    [ObservableProperty]
    private int _pendingPayments;

    public override async Task OnAppearingAsync()
    {
        await ExecuteAsync(async () =>
        {
            SetGreeting();
            await LoadDashboardDataAsync();
        });
    }

    private void SetGreeting()
    {
        var hour = DateTime.Now.Hour;
        Greeting = hour switch
        {
            < 12 => "Selamat Pagi",
            < 15 => "Selamat Siang",
            < 18 => "Selamat Sore",
            _ => "Selamat Malam"
        };
    }

    private async Task LoadDashboardDataAsync()
    {
        // Placeholder — will be replaced with real API calls in next phase
        await Task.Delay(500);

        TotalRevenue = 45_750_000;
        TotalExpenses = 12_300_000;
        NetProfit = TotalRevenue - TotalExpenses;
        ActiveRentals = 8;
        PendingPayments = 3;
        UserName = "Admin";
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await authService.LogoutAsync();
        await Shell.Current.GoToAsync("//login");
    }

    [RelayCommand]
    private async Task RefreshAsync() =>
        await OnAppearingAsync();
}
