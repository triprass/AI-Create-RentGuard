using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RentGuard.Mobile.Helpers;

/// <summary>
/// Base ViewModel for all MAUI ViewModels.
/// Provides common state management: loading, error, navigation.
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public bool IsNotBusy => !IsBusy;

    protected void SetBusy(bool busy)
    {
        IsBusy = busy;
        if (busy) ClearError();
    }

    protected void SetError(string message)
    {
        ErrorMessage = message;
        HasError = !string.IsNullOrEmpty(message);
    }

    protected void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    protected async Task ExecuteAsync(Func<Task> operation, string? errorMessage = null)
    {
        if (IsBusy) return;

        try
        {
            SetBusy(true);
            await operation();
        }
        catch (Exception ex)
        {
            SetError(errorMessage ?? ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    protected async Task<T?> ExecuteAsync<T>(Func<Task<T>> operation, string? errorMessage = null)
    {
        if (IsBusy) return default;

        try
        {
            SetBusy(true);
            return await operation();
        }
        catch (Exception ex)
        {
            SetError(errorMessage ?? ex.Message);
            return default;
        }
        finally
        {
            SetBusy(false);
        }
    }

    public virtual Task InitializeAsync() => Task.CompletedTask;
    public virtual Task OnAppearingAsync() => Task.CompletedTask;
    public virtual Task OnDisappearingAsync() => Task.CompletedTask;
}
