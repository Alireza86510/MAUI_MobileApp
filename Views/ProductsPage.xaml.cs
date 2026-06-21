using MauiApp.Models;
using MauiApp.Services;
using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class ProductsPage : ContentPage
{
    private readonly IAuthService _auth;

    public ProductsPage(ProductsViewModel vm, IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateAuthButtons();
    }

    private void UpdateAuthButtons()
    {
        var logged = _auth.IsLoggedIn;
        LoginBtn.IsVisible = !logged;
        RegisterBtn.IsVisible = !logged;
        ProfileBtn.IsVisible = logged;
        LogoutBtn.IsVisible = logged;
        AdminBtn.IsVisible = logged && _auth.IsAdmin;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("login");
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("register");
    }

    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("profile");
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        await _auth.LogoutAsync();
        UpdateAuthButtons();
        await Shell.Current.GoToAsync("login");
    }

    private async void OnAdminClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("admin");
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Product p)
        {
            await Shell.Current.GoToAsync($"productdetail?productId={p.Id}");
        }
    }

    private async void OnViewClicked(object? sender, EventArgs e)
    {
        if (sender is Button b && b.CommandParameter is string id)
        {
            await Shell.Current.GoToAsync($"productdetail?productId={id}");
        }
    }

    private async void OnEditProductClicked(object? sender, EventArgs e)
    {
        if (sender is Button b && b.CommandParameter is string id)
        {
            if (_auth.IsAdmin)
            {
                await Shell.Current.GoToAsync($"admin/edit?productId={id}");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Access denied", "Admin only", "OK");
            }
        }
    }
}