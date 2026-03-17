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
/// ProductRepository için unit testler
/// </summary>
public class ProductRepositoryTests
{
    [Fact]
    public async Task AddAsync_WithValidProduct_ShouldReturnProduct()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var product = new Product
        {
            Id = 1,
            Name = "Test Ürün",
            Description = "Test açıklaması",
            Price = 100m,
            Stock = 10,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync(product);

        // Act
        var result = await mockRepository.Object.AddAsync(product);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Price, result.Price);
        mockRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnProduct()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var product = new Product { Id = 1, Name = "Test Ürün", Price = 100m };

        mockRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        // Act
        var result = await mockRepository.Object.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        mockRepository
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await mockRepository.Object.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
        mockRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Ürün 1", Price = 100m },
            new Product { Id = 2, Name = "Ürün 2", Price = 200m },
            new Product { Id = 3, Name = "Ürün 3", Price = 300m }
        };

        mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        // Act
        var result = await mockRepository.Object.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithValidProduct_ShouldReturnUpdatedProduct()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var product = new Product
        {
            Id = 1,
            Name = "Updated Ürün",
            Price = 150m,
            UpdatedDate = DateTime.UtcNow
        };

        mockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Product>()))
            .ReturnsAsync(product);

        // Act
        var result = await mockRepository.Object.UpdateAsync(product);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Ürün", result.Name);
        Assert.Equal(150m, result.Price);
        mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        mockRepository
            .Setup(r => r.DeleteAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await mockRepository.Object.DeleteAsync(1);

        // Assert
        Assert.True(result);
        mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetByNameAsync_WithValidName_ShouldReturnProduct()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var product = new Product { Id = 1, Name = "Laptop", Price = 999m };

        mockRepository
            .Setup(r => r.GetByNameAsync("Laptop"))
            .ReturnsAsync(product);

        // Act
        var result = await mockRepository.Object.GetByNameAsync("Laptop");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Laptop", result.Name);
        mockRepository.Verify(r => r.GetByNameAsync("Laptop"), Times.Once);
    }

    [Fact]
    public async Task GetActiveProductsAsync_ShouldReturnOnlyActiveProducts()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var activeProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Ürün 1", IsActive = true },
            new Product { Id = 2, Name = "Ürün 2", IsActive = true }
        };

        mockRepository
            .Setup(r => r.GetActiveProductsAsync())
            .ReturnsAsync(activeProducts);

        // Act
        var result = await mockRepository.Object.GetActiveProductsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.True(p.IsActive));
        mockRepository.Verify(r => r.GetActiveProductsAsync(), Times.Once);
    }

    [Fact]
    public async Task GetLowStockProductsAsync_ShouldReturnProductsWithLowStock()
    {
        // Arrange
        var mockRepository = new Mock<IProductRepository>();
        var lowStockProducts = new List<Product>
        {
            new Product { Id = 1, Name = "Ürün 1", Stock = 3 },
            new Product { Id = 2, Name = "Ürün 2", Stock = 5 }
        };

        mockRepository
            .Setup(r => r.GetLowStockProductsAsync(10))
            .ReturnsAsync(lowStockProducts);

        // Act
        var result = await mockRepository.Object.GetLowStockProductsAsync(10);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.True(p.Stock < 10));
        mockRepository.Verify(r => r.GetLowStockProductsAsync(10), Times.Once);
    }
}
