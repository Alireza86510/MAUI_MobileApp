using SQLite;
using MauiApp.Models;
using System.IO;

namespace MauiApp.Data;

public class AppDb
{
    private readonly SQLiteConnection _db;

    public AppDb(string dbPath)
    {
        _db = new SQLiteConnection(dbPath);
        _db.CreateTable<Product>();
        _db.CreateTable<User>();
        _db.CreateTable<CartItem>();

        // seed products if empty
        if (!_db.Table<Product>().Any())
        {
            var list = new List<Product>
            {
                new Product { Name = "Ultrabook Pro 14", Description = "Lightweight ultrabook with 14-inch display", Price = 1299.99m, ImageUrl = "dotnet_bot.png" },
                new Product { Name = "Gaming Beast 17", Description = "High-performance gaming laptop with RTX GPU", Price = 2199.00m, ImageUrl = "dotnet_bot.png" },
                new Product { Name = "Workstation X1", Description = "Mobile workstation for content creators", Price = 2499.50m, ImageUrl = "dotnet_bot.png" }
            };
            _db.InsertAll(list);
        }


    }

    // Product CRUD
    public void AddProduct(Product p) => _db.Insert(p);
    public void UpdateProduct(Product p) => _db.Update(p);
    public void DeleteProduct(Product p) => _db.Delete(p);

    public IEnumerable<Product> GetProducts() => _db.Table<Product>().ToList();
    public Product? GetProduct(string id) => _db.Find<Product>(id);

    public User? GetUser(string username)
    {
        if (string.IsNullOrEmpty(username)) return null;
        // try primary key lookup first
        var byPk = _db.Find<User>(username);
        if (byPk != null) return byPk;
        // fallback to case-insensitive search using SQL lower() to avoid unsupported CLR method translation
        try
        {
            var lowered = username.ToLowerInvariant();
            return _db.FindWithQuery<User>("SELECT * FROM \"User\" WHERE lower(Username) = ?", lowered);
        }
        catch
        {
            // last resort: fetch in-memory and compare case-insensitively
            return _db.Table<User>().ToList().FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        }
    }
    public void AddUser(User u) => _db.Insert(u);
    public void UpdateUser(User u) => _db.Update(u);

    public IEnumerable<CartItem> GetCartItems() => _db.Table<CartItem>().ToList();
    public void AddCartItem(CartItem item) => _db.Insert(item);
    public void RemoveCartItem(CartItem item) => _db.Delete(item);
    public void UpdateCartItem(CartItem item) => _db.Update(item);
    public void ClearCart() => _db.DeleteAll<CartItem>();
}
