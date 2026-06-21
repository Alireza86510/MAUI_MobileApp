using System.Security.Cryptography;
using MauiApp.Models;
using MauiApp.Data;
using Microsoft.Maui.Storage;
using System.IO;

namespace MauiApp.Services;

public class AuthService : IAuthService
{
    public event System.Action? AuthStateChanged;

    private const string CurrentUserKey = "demo_current_user";
    private readonly AppDb _db;

    public AuthService()
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "appdata.db3");
        _db = new AppDb(dbPath);
        EnsureAdminExists();
    }

    private void EnsureAdminExists()
    {
        if (_db.GetUser("admin") != null) return;
        _db.AddUser(new User { Username = "admin", Password = Hash("admin"), Role = "Admin" });
    }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Preferences.Get(CurrentUserKey, string.Empty));
    public string? CurrentUsername => Preferences.Get(CurrentUserKey, null);

    public bool IsAdmin
    {
        get
        {
            var user = CurrentUsername != null ? _db.GetUser(CurrentUsername) : null;
            return user?.Role == "Admin";
        }
    }

    internal static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    private static bool Verify(string password, string stored)
    {
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;
        var salt = Convert.FromBase64String(parts[0]);
        var storedHash = Convert.FromBase64String(parts[1]);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);
        return CryptographicOperations.FixedTimeEquals(hash, storedHash);
    }

    public Task<bool> RegisterAsync(string username, string password)
    {
        username = username?.Trim() ?? string.Empty;
        if (_db.GetUser(username) != null)
            return Task.FromResult(false);
        _db.AddUser(new User { Username = username, Password = Hash(password), Role = "User" });
        Preferences.Set(CurrentUserKey, username);
        AuthStateChanged?.Invoke();
        return Task.FromResult(true);
    }

    public Task<bool> LoginAsync(string username, string password)
    {
        username = username?.Trim() ?? string.Empty;
        var found = _db.GetUser(username);
        if (found == null) return Task.FromResult(false);

        if (found.Password.Contains(':'))
        {
            if (!Verify(password, found.Password))
                return Task.FromResult(false);
        }
        else
        {
            if (found.Password != password)
                return Task.FromResult(false);
            found.Password = Hash(password);
            _db.UpdateUser(found);
        }

        Preferences.Set(CurrentUserKey, found.Username);
        AuthStateChanged?.Invoke();
        return Task.FromResult(true);
    }

    public Task LogoutAsync()
    {
        Preferences.Remove(CurrentUserKey);
        AuthStateChanged?.Invoke();
        return Task.CompletedTask;
    }

    public Task<bool> UpdatePasswordAsync(string username, string newPassword)
    {
        var user = _db.GetUser(username);
        if (user == null) return Task.FromResult(false);
        user.Password = Hash(newPassword);
        _db.UpdateUser(user);
        return Task.FromResult(true);
    }
}
