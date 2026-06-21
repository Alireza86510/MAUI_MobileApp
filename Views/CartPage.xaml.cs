using MauiApp.Models;
using MauiApp.Services;
using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class CartPage : ContentPage
{
    private readonly CartViewModel _vm;
    private readonly ICartService _cartService;

    public CartPage(CartViewModel vm, ICartService cartService)
    {
        InitializeComponent();
        _vm = vm;
        _cartService = cartService;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Refresh();
    }

    private async void OnGoShoppingClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//products");
    }

    private void OnRemoveClicked(object? sender, EventArgs e)
    {
        if (sender is Button b && b.BindingContext is Product p)
        {
            _cartService.RemoveFromCart(p);
            _vm.Refresh();
        }
    }
}