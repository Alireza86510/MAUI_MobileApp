using MauiApp.ViewModels;

namespace MauiApp.Views;

[QueryProperty("ProductId", "productId")]
public partial class AdminProductEditPage : ContentPage
{
    private readonly AdminProductViewModel _vm;
    private string? _productId;

    public AdminProductEditPage(AdminProductViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    public string ProductId
    {
        get => _productId ?? string.Empty;
        set => _productId = value;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!string.IsNullOrEmpty(_productId))
        {
            _vm.LoadFromId(_productId);
        }
    }
}