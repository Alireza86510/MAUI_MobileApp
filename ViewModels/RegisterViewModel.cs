using System.Windows.Input;
using MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private string _username = string.Empty;
    private string _password = string.Empty;

    public RegisterViewModel(IAuthService authService)
    {
        _authService = authService;
        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public ICommand RegisterCommand { get; }

    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Validation", "Please enter both username and password", "OK");
            return;
        }
        if (Password.Length < 4)
        {
            await Shell.Current.DisplayAlertAsync("Validation", "Password must be at least 4 characters", "OK");
            return;
        }
        var ok = await _authService.RegisterAsync(Username.Trim(), Password);
        if (ok)
        {
            await Shell.Current.GoToAsync("//products");
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Register failed", "Username already exists", "OK");
        }
    }
}
