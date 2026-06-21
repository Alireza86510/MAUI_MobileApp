using MauiApp.Models;
using MauiApp.Services;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class ProductDetailViewModel : BaseViewModel
{
    private readonly ICartService _cartService;
    private Product? _product;

    public ProductDetailViewModel(ICartService cartService)
    {
        _cartService = cartService;
        AddToCartCommand = new Command(async () => await AddToCart());
    }

    public Product? Product { get => _product; set => SetProperty(ref _product, value); }
    public Command AddToCartCommand { get; }

    private async Task AddToCart()
    {
        if (Product == null) return;
        _cartService.AddToCart(Product);
        await Shell.Current.DisplayAlertAsync("Added to cart", $"{Product.Name} has been added to your cart", "OK");
    }
}
