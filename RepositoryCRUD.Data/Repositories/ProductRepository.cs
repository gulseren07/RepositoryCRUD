using Microsoft.EntityFrameworkCore;
using RepositoryCRUD.Data.Context;
using RepositoryCRUD.Domain.Entities;

namespace RepositoryCRUD.Data.Repositories;

/// <summary>
/// Product Repository Implementation - Ürün CRUD ve özel işlemleri
/// </summary>
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Product?> GetByNameAsync(string name)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Name == name);
    }

    public async Task<List<Product>> GetActiveProductsAsync()
    {
        return await _dbSet.Where(p => p.IsActive).ToListAsync();
    }

    public async Task<List<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        return await _dbSet
            .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
            .ToListAsync();
    }

    public async Task<List<Product>> GetLowStockProductsAsync(int threshold)
    {
        return await _dbSet
            .Where(p => p.Stock < threshold && p.IsActive)
            .OrderBy(p => p.Stock)
            .ToListAsync();
    }
}
