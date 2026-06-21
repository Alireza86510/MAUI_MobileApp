namespace MauiApp.Services;

public interface IAuthService
{
    Task<bool> RegisterAsync(string username, string password);
    Task<bool> LoginAsync(string username, string password);
    Task LogoutAsync();
    Task<bool> UpdatePasswordAsync(string username, string newPassword);
    event System.Action? AuthStateChanged;
    bool IsLoggedIn { get; }
    bool IsAdmin { get; }
    string? CurrentUsername { get; }
}
