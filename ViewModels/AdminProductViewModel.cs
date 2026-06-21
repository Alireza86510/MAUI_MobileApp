using MauiApp.Models;
using MauiApp.Services;
using Microsoft.Maui.Controls;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MauiApp.ViewModels;

public class AdminProductViewModel : BaseViewModel
{
    private readonly IProductService _productService;
    private Product _product = new();

    public AdminProductViewModel(IProductService productService)
    {
        _productService = productService;
        SaveCommand = new Command(Save);
        PickImageCommand = new Command(async () => await PickImage());
    }

    public Product Product { get => _product; set => SetProperty(ref _product, value); }
    public Command SaveCommand { get; }
    public Command PickImageCommand { get; }

    private ImageSource? _imagePreviewSource;
    public ImageSource? ImagePreviewSource
    {
        get => _imagePreviewSource;
        set => SetProperty(ref _imagePreviewSource, value);
    }

    public string PriceText
    {
        get => Product.Price.ToString();
        set
        {
            if (decimal.TryParse(value, out var d))
                Product.Price = d;
            OnPropertyChanged(nameof(PriceText));
        }
    }

    public async void LoadFromId(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Product = new Product();
            return;
        }
        var p = await _productService.GetProductByIdAsync(id);
        if (p != null)
        {
            Product = p;
            LoadImagePreview();
        }
    }

    private void LoadImagePreview()
    {
        if (string.IsNullOrEmpty(Product.ImageUrl))
        {
            ImagePreviewSource = null;
            return;
        }
        ImagePreviewSource = Product.ImageUrl.StartsWith("http", System.StringComparison.OrdinalIgnoreCase)
            ? ImageSource.FromUri(new System.Uri(Product.ImageUrl))
            : ImageSource.FromFile(Product.ImageUrl);
    }

    private async Task PickImage()
    {
        var results = await MediaPicker.PickPhotosAsync(new MediaPickerOptions
        {
            Title = "Select product image"
        });

        var result = results?.FirstOrDefault();
        if (result == null) return;

        var imagesDir = Path.Combine(FileSystem.AppDataDirectory, "productImages");
        Directory.CreateDirectory(imagesDir);

        var ext = Path.GetExtension(result.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var destPath = Path.Combine(imagesDir, fileName);

        using var sourceStream = await result.OpenReadAsync();
        using var destStream = File.OpenWrite(destPath);
        await sourceStream.CopyToAsync(destStream);

        Product.ImageUrl = destPath;
        ImagePreviewSource = ImageSource.FromFile(destPath);
    }

    private async void Save()
    {
        if (string.IsNullOrEmpty(Product.Id))
            Product.Id = Guid.NewGuid().ToString();
        var exists = await _productService.GetProductByIdAsync(Product.Id) != null;
        if (exists) _productService.UpdateProduct(Product);
        else _productService.AddProduct(Product);
        await Shell.Current.GoToAsync("..");
    }
}