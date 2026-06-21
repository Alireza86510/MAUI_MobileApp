using MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private string _username = string.Empty;
    private string _password = string.Empty;

    public ProfileViewModel(IAuthService auth)
    {
        _auth = auth;
        _username = auth.CurrentUsername ?? string.Empty;
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public Command SaveCommand { get; }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Validation", "Please enter a new password", "OK");
            return;
        }
        if (Password.Length < 4)
        {
            await Shell.Current.DisplayAlertAsync("Validation", "Password must be at least 4 characters", "OK");
            return;
        }
        var ok = await _auth.UpdatePasswordAsync(Username, Password);
        if (ok)
        {
            await Shell.Current.DisplayAlertAsync("Profile", "Password updated successfully", "OK");
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Profile", "Update failed", "OK");
        }
    }
}
