using MauiApp.Models;
using MauiApp.Services;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class AdminProductsViewModel : BaseViewModel
{
    private readonly IProductService _productService;
    public ObservableCollection<Product> Products { get; } = new();

    public AdminProductsViewModel(IProductService productService)
    {
        _productService = productService;
        AddCommand = new Command(async () => await Shell.Current.GoToAsync("admin/edit"));
        EditCommand = new Command<string>(async (id) => await Shell.Current.GoToAsync($"admin/edit?productId={id}"));
        DeleteCommand = new Command<Product>(Delete);
    }

    public Command AddCommand { get; }
    public Command<string> EditCommand { get; }
    public Command<Product> DeleteCommand { get; }

    public void Load()
    {
        Products.Clear();
        foreach (var p in _productService.GetProductsAsync().Result)
            Products.Add(p);
    }

    private void Delete(Product p)
    {
        _productService.DeleteProduct(p);
        Products.Remove(p);
    }
}