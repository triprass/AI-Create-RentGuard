using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RentGuard.Mobile.Helpers;
using RentGuard.Mobile.Services.Auth;

namespace RentGuard.Mobile.Features.Auth.ViewModels;

/// <summary>
/// Login screen ViewModel.
/// Handles credential validation and authentication flow.
/// </summary>
public partial class LoginViewModel(IAuthService authService) : BaseViewModel
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string _email = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _isPasswordVisible;

    [ObservableProperty]
    private bool _rememberMe;

    private bool CanLogin =>
        !string.IsNullOrWhiteSpace(Email) &&
        !string.IsNullOrWhiteSpace(Password) &&
        Password.Length >= 6 &&
        !IsBusy;

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        await ExecuteAsync(async () =>
        {
            var success = await authService.LoginAsync(Email.Trim(), Password);

            if (success)
            {
                await Shell.Current.GoToAsync("//dashboard");
            }
            else
            {
                SetError("Email atau password salah. Silakan coba lagi.");
            }
        }, "Gagal masuk. Periksa koneksi internet Anda.");
    }

    [RelayCommand]
    private void TogglePasswordVisibility() =>
        IsPasswordVisible = !IsPasswordVisible;

    [RelayCommand]
    private async Task ForgotPasswordAsync() =>
        await Shell.Current.GoToAsync("forgot-password");
}
