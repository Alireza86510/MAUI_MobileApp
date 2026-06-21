using MauiApp.Models;
using MauiApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class ProductsViewModel : BaseViewModel
{
    private readonly IProductService _productService;
    private readonly IAuthService _authService;
    private bool _isRefreshing;

    public ObservableCollection<Product> Products { get; } = new();

    public ProductsViewModel(IProductService productService, IAuthService authService)
    {
        _productService = productService;
        _authService = authService;
        RefreshCommand = new Command(async () => await LoadProducts());
        MainThread.BeginInvokeOnMainThread(async () => await LoadProducts());
    }

    public bool IsAdmin => _authService.IsAdmin;

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public ICommand RefreshCommand { get; }

    private async Task LoadProducts()
    {
        IsRefreshing = true;
        var items = await _productService.GetProductsAsync();
        Products.Clear();
        foreach (var p in items)
            Products.Add(p);
        IsRefreshing = false;
    }
}