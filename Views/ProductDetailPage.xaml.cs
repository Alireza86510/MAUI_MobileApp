using MauiApp.Services;
using MauiApp.ViewModels;

namespace MauiApp.Views;

[QueryProperty("ProductId", "productId")]
public partial class ProductDetailPage : ContentPage
{
    private readonly IProductService _productService;

    public ProductDetailPage(ProductDetailViewModel vm, IProductService productService)
    {
        InitializeComponent();
        BindingContext = vm;
        _productService = productService;
    }

    public string ProductId
    {
        set
        {
            LoadProduct(value);
        }
    }

    private async void LoadProduct(string id)
    {
        var p = await _productService.GetProductByIdAsync(id);
        if (p != null)
        {
            ((ProductDetailViewModel)BindingContext).Product = p;
        }
    }
}
