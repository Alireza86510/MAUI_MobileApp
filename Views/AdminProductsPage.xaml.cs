using MauiApp.Models;
using MauiApp.Services;
using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class AdminProductsPage : ContentPage
{
    private readonly AdminProductsViewModel _vm;

    public AdminProductsPage(AdminProductsViewModel vm, IAuthService auth)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;

        if (!auth.IsLoggedIn || !auth.IsAdmin)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlertAsync("Access denied", "Admin access required", "OK");
                await Shell.Current.GoToAsync("//products");
            });
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Load();
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (sender is Button b && b.CommandParameter is string id)
        {
            await Shell.Current.GoToAsync($"admin/edit?productId={id}");
        }
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is Button b && b.BindingContext is Product p)
        {
            _vm.DeleteCommand.Execute(p);
        }
    }

    private void OnSwipeDelete(object? sender, EventArgs e)
    {
        if (sender is SwipeItem si && si.CommandParameter is string id)
        {
            var p = _vm.Products.FirstOrDefault(x => x.Id == id);
            if (p != null)
                _vm.DeleteCommand.Execute(p);
        }
    }
}