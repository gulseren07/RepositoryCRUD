using AutoMapper;
using Moq;
using Xunit;
using RepositoryCRUD.Data.Repositories;
using RepositoryCRUD.Domain.Entities;
using RepositoryCRUD.Services;
using RepositoryCRUD.Services.DTOs;
using RepositoryCRUD.Services.Mapping;

namespace RepositoryCRUD.Tests;

/// <summary>
/// ProductService için unit testler - Mapper ve Repository mock ile
/// </summary>
public class ProductServiceTests
{
    private readonly IMapper _mapper;
    private readonly Mock<IProductRepository> _mockRepository;
    private readonly IProductService _productService;

    public ProductServiceTests()
    {
        // AutoMapper configurasyonu
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();

        // Repository mock'ı
        _mockRepository = new Mock<IProductRepository>();

        // Service'i initialize et
        _productService = new ProductService(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task CreateProductAsync_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        var createDto = new ProductCreateDto
        {
            Name = "Yeni Ürün",
            Description = "Açıklama",
            Price = 99.99m,
            Stock = 50
        };

        var createdProduct = new Product
        {
            Id = 1,
            Name = createDto.Name,
            Description = createDto.Description,
            Price = createDto.Price,
            Stock = createDto.Stock,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        _mockRepository
            .Setup(r => r.GetByNameAsync(createDto.Name))
            .ReturnsAsync((Product?)null);

        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync(createdProduct);

        // Act
        var result = await _productService.CreateProductAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(createDto.Name, result.Name);
        Assert.Equal(createDto.Price, result.Price);
        _mockRepository.Verify(r => r.GetByNameAsync(createDto.Name), Times.Once);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_WithDuplicateName_ShouldThrowException()
    {
        // Arrange
        var createDto = new ProductCreateDto
        {
            Name = "Mevcut Ürün",
            Description = "Açıklama",
            Price = 99.99m,
            Stock = 50
        };

        var existingProduct = new Product { Id = 1, Name = createDto.Name };

        _mockRepository
            .Setup(r => r.GetByNameAsync(createDto.Name))
            .ReturnsAsync(existingProduct);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _productService.CreateProductAsync(createDto));

        Assert.Contains($"Ürün '{createDto.Name}' zaten mevcut", exception.Message);
        _mockRepository.Verify(r => r.GetByNameAsync(createDto.Name), Times.Once);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task GetProductByIdAsync_WithValidId_ShouldReturnProductDto()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            Name = "Test Ürünü",
            Price = 100m,
            Stock = 10,
            CreatedDate = DateTime.UtcNow
        };

        _mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        // Act
        var result = await _productService.GetProductByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Ürünü", result.Name);
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetAllProductsAsync_ShouldReturnAllProductDtos()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Ürün 1", Price = 100m },
            new Product { Id = 2, Name = "Ürün 2", Price = 200m }
        };

        _mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        // Act
        var result = await _productService.GetAllProductsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.NotEqual(0, p.Id));
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateProductAsync_WithValidData_ShouldUpdateProduct()
    {
        // Arrange
        var updateDto = new ProductUpdateDto
        {
            Id = 1,
            Name = "Güncellenmiş Ürün",
            Description = "Yeni açıklama",
            Price = 150m,
            Stock = 25,
            IsActive = true
        };

        var existingProduct = new Product
        {
            Id = 1,
            Name = "Eski Ürün",
            Price = 100m,
            Stock = 10
        };

        var updatedProduct = new Product
        {
            Id = updateDto.Id,
            Name = updateDto.Name,
            Price = updateDto.Price,
            Stock = updateDto.Stock,
            UpdatedDate = DateTime.UtcNow
        };

        _mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        _mockRepository
            .Setup(r => r.GetByNameAsync(updateDto.Name))
            .ReturnsAsync((Product?)null);

        _mockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Product>()))
            .ReturnsAsync(updatedProduct);

        // Act
        var result = await _productService.UpdateProductAsync(updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateDto.Name, result.Name);
        Assert.Equal(updateDto.Price, result.Price);
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProductAsync_WithNonExistentId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var updateDto = new ProductUpdateDto { Id = 999 };

        _mockRepository
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _productService.UpdateProductAsync(updateDto));

        _mockRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.DeleteAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _productService.DeleteProductAsync(1);

        // Assert
        Assert.True(result);
        _mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetProductByNameAsync_WithValidName_ShouldReturnProductDto()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Laptop" };

        _mockRepository
            .Setup(r => r.GetByNameAsync("Laptop"))
            .ReturnsAsync(product);

        // Act
        var result = await _productService.GetProductByNameAsync("Laptop");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Laptop", result.Name);
        _mockRepository.Verify(r => r.GetByNameAsync("Laptop"), Times.Once);
    }

    [Fact]
    public async Task GetActiveProductsAsync_ShouldReturnOnlyActiveDtos()
    {
        // Arrange
        var activeProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Aktif 1", IsActive = true },
            new Product { Id = 2, Name = "Aktif 2", IsActive = true }
        };

        _mockRepository
            .Setup(r => r.GetActiveProductsAsync())
            .ReturnsAsync(activeProducts);

        // Act
        var result = await _productService.GetActiveProductsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.True(p.IsActive));
    }

    [Fact]
    public async Task GetProductsByPriceRangeAsync_ShouldReturnProductsDtos()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Ürün 1", Price = 50m },
            new Product { Id = 2, Name = "Ürün 2", Price = 75m }
        };

        _mockRepository
            .Setup(r => r.GetProductsByPriceRangeAsync(50, 100))
            .ReturnsAsync(products);

        // Act
        var result = await _productService.GetProductsByPriceRangeAsync(50, 100);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetLowStockProductsAsync_ShouldReturnLowStockProductDtos()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Ürün 1", Stock = 3 }
        };

        _mockRepository
            .Setup(r => r.GetLowStockProductsAsync(10))
            .ReturnsAsync(products);

        // Act
        var result = await _productService.GetLowStockProductsAsync(10);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
    }
}
