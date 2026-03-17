using RepositoryCRUD.Domain.Entities;

namespace RepositoryCRUD.Data.Repositories;

/// <summary>
/// Product Repository Interface - Ürün özel işlemleri için arayüz
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByNameAsync(string name);
    
    Task<List<Product>> GetActiveProductsAsync();
    
    Task<List<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    
    Task<List<Product>> GetLowStockProductsAsync(int threshold);
}
