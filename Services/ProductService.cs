using MauiApp.Models;
using MauiApp.Data;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MauiApp.Services;

public class ProductService : IProductService
{
    private readonly AppDb _db;

    public ProductService()
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "appdata.db3");
        _db = new AppDb(dbPath);
        try
        {
            var imagesDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Resources", "Images");
            if (!Directory.Exists(imagesDir))
            {
                Directory.CreateDirectory(imagesDir);
            }

            var fileNames = new[] { "dotnet_bot.png" };
            foreach (var fileName in fileNames)
            {
                var possibleSources = new[]
                {
                    Path.Combine(AppContext.BaseDirectory ?? string.Empty, "Resources", "Images", fileName),
                    Path.Combine(AppContext.BaseDirectory ?? string.Empty, fileName)
                };

                var destPath = Path.Combine(imagesDir, fileName);
                if (File.Exists(destPath))
                    continue;

                foreach (var src in possibleSources)
                {
                    if (File.Exists(src))
                    {
                        File.Copy(src, destPath, overwrite: true);
                        break;
                    }
                }
            }
        }
        catch
        {
            // Don't throw from service constructor if copying images fails; best-effort only.
        }
    }

    public Task<IEnumerable<Product>> GetProductsAsync()
    {
        var products = _db.GetProducts() ?? Enumerable.Empty<Product>();
        return Task.FromResult(products);
    }

    public Task<Product?> GetProductByIdAsync(string id)
    {
        return Task.FromResult(_db.GetProduct(id));
    }

    public void AddProduct(Product product) => _db.AddProduct(product);
    public void UpdateProduct(Product product) => _db.UpdateProduct(product);
    public void DeleteProduct(Product product) => _db.DeleteProduct(product);
}
