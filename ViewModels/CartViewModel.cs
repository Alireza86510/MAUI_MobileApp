using MauiApp.Models;
using MauiApp.Services;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace MauiApp.ViewModels;

public class CartViewModel : BaseViewModel
{
    private readonly ICartService _cartService;

    public CartViewModel(ICartService cartService)
    {
        _cartService = cartService;
        Items = new ObservableCollection<Product>();
        ClearCommand = new Command(() => { _cartService.Clear(); Refresh(); });
    }

    public ObservableCollection<Product> Items { get; }
    public decimal Total => _cartService.Total;
    public Command ClearCommand { get; }

    public void Refresh()
    {
        Items.Clear();
        foreach (var item in _cartService.Items)
            Items.Add(item);
        OnPropertyChanged(nameof(Total));
    }
}
