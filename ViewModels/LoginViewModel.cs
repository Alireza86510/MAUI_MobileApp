using System.Windows.Input;
using MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private string _username = string.Empty;
    private string _password = string.Empty;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        LoginCommand = new Command(async () => await LoginAsync());
    }

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public ICommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Validation", "Please enter both username and password", "OK");
            return;
        }
        var ok = await _authService.LoginAsync(Username.Trim(), Password);
        if (ok)
        {
            await Shell.Current.GoToAsync("//products");
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Login failed", "Invalid credentials", "OK");
        }
    }
}
