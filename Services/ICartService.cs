using MauiApp.Models;

namespace MauiApp.Services;

public interface ICartService
{
    IReadOnlyList<Product> Items { get; }
    void AddToCart(Product product);
    void RemoveFromCart(Product product);
    decimal Total { get; }
    void Clear();
}
