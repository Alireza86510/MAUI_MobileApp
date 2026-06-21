using MauiApp.Models;
using MauiApp.Data;
using System.IO;

namespace MauiApp.Services;

public class CartService : ICartService
{
    private readonly AppDb _db;

    public CartService()
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "appdata.db3");
        _db = new AppDb(dbPath);
    }

    public IReadOnlyList<Product> Items => _db.GetCartItems().SelectMany(ci =>
    {
        var p = _db.GetProduct(ci.ProductId);
        return p != null ? Enumerable.Repeat(p, ci.Quantity) : Enumerable.Empty<Product>();
    }).ToList();

    public decimal Total => Items.Sum(i => i.Price);

    public void AddToCart(Product product)
    {
        var existing = _db.GetCartItems().FirstOrDefault(ci => ci.ProductId == product.Id);
        if (existing != null)
        {
            existing.Quantity++;
            _db.UpdateCartItem(existing);
        }
        else
        {
            _db.AddCartItem(new Data.CartItem { ProductId = product.Id, Quantity = 1 });
        }
    }

    public void RemoveFromCart(Product product)
    {
        var existing = _db.GetCartItems().FirstOrDefault(ci => ci.ProductId == product.Id);
        if (existing != null)
        {
            if (existing.Quantity > 1)
            {
                existing.Quantity--;
                _db.UpdateCartItem(existing);
            }
            else
            {
                _db.RemoveCartItem(existing);
            }
        }
    }

    public void Clear()
    {
        _db.ClearCart();
    }
}
