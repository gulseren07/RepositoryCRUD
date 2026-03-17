using AutoMapper;
using RepositoryCRUD.Data.Repositories;
using RepositoryCRUD.Domain.Entities;
using RepositoryCRUD.Services.DTOs;

namespace RepositoryCRUD.Services;

/// <summary>
/// Product Service - Business logic işlemleri
/// </summary>
public interface IProductService
{
    Task<ProductReadDto?> GetProductByIdAsync(int id);
    
    Task<List<ProductReadDto>> GetAllProductsAsync();
    
    Task<ProductReadDto> CreateProductAsync(ProductCreateDto createDto);
    
    Task<ProductReadDto> UpdateProductAsync(ProductUpdateDto updateDto);
    
    Task<bool> DeleteProductAsync(int id);
    
    Task<ProductReadDto?> GetProductByNameAsync(string name);
    
    Task<List<ProductReadDto>> GetActiveProductsAsync();
    
    Task<List<ProductReadDto>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    
    Task<List<ProductReadDto>> GetLowStockProductsAsync(int threshold);
}

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository repository, IMapper mapper)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ProductReadDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : _mapper.Map<ProductReadDto>(product);
    }

    public async Task<List<ProductReadDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();
        return _mapper.Map<List<ProductReadDto>>(products);
    }

    public async Task<ProductReadDto> CreateProductAsync(ProductCreateDto createDto)
    {
        // Ürün adının benzersiz olduğunu kontrol et
        var existingProduct = await _repository.GetByNameAsync(createDto.Name);
        if (existingProduct != null)
            throw new InvalidOperationException($"Ürün '{createDto.Name}' zaten mevcut.");

        var product = _mapper.Map<Product>(createDto);
        var createdProduct = await _repository.AddAsync(product);
        return _mapper.Map<ProductReadDto>(createdProduct);
    }

    public async Task<ProductReadDto> UpdateProductAsync(ProductUpdateDto updateDto)
    {
        var existingProduct = await _repository.GetByIdAsync(updateDto.Id);
        if (existingProduct == null)
            throw new KeyNotFoundException($"Id {updateDto.Id} ile ürün bulunamadı.");

        // Ürün adı değişirse, yeni adın benzersiz olduğunu kontrol et
        if (existingProduct.Name != updateDto.Name)
        {
            var duplicateName = await _repository.GetByNameAsync(updateDto.Name);
            if (duplicateName != null)
                throw new InvalidOperationException($"Ürün '{updateDto.Name}' zaten mevcut.");
        }

        _mapper.Map(updateDto, existingProduct);
        var updatedProduct = await _repository.UpdateAsync(existingProduct);
        return _mapper.Map<ProductReadDto>(updatedProduct);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<ProductReadDto?> GetProductByNameAsync(string name)
    {
        var product = await _repository.GetByNameAsync(name);
        return product == null ? null : _mapper.Map<ProductReadDto>(product);
    }

    public async Task<List<ProductReadDto>> GetActiveProductsAsync()
    {
        var products = await _repository.GetActiveProductsAsync();
        return _mapper.Map<List<ProductReadDto>>(products);
    }

    public async Task<List<ProductReadDto>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        var products = await _repository.GetProductsByPriceRangeAsync(minPrice, maxPrice);
        return _mapper.Map<List<ProductReadDto>>(products);
    }

    public async Task<List<ProductReadDto>> GetLowStockProductsAsync(int threshold)
    {
        var products = await _repository.GetLowStockProductsAsync(threshold);
        return _mapper.Map<List<ProductReadDto>>(products);
    }
}
