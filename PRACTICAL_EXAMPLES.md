# Repository Pattern & CRUD İşlemleri - Pratik Örnekler

Bu belge, hazırlanmış proje üzerinde nasıl Repository Pattern ve CRUD işlemlerini gerçekleştireceğinizi gösterir.

## 📌 İçerik

1. [Temel CRUD İşlemleri](#temel-crud-işlemleri)
2. [Repository Pattern Kullanımı](#repository-pattern-kullanımı)
3. [AutoMapper ile DTO Dönüştürme](#automapper-ile-dto-dönüştürme)
4. [Mock ile Unit Test Yazma](#mock-ile-unit-test-yazma)
5. [SQL Server Object Explorer Entegrasyonu](#sql-server-object-explorer-entegrasyonu)
6. [Hata Yönetimi ve Validasyon](#hata-yönetimi-ve-validasyon)

---

## 🛠️ Temel CRUD İşlemleri

### CREATE (Oluştur)

#### Yöntem 1: Service Aracılığıyla
```csharp
var createDto = new ProductCreateDto
{
    Name = "HP Laptop",
    Description = "15.6 inç dizüstü bilgisayar",
    Price = 799.99m,
    Stock = 30
};

try
{
    var product = await productService.CreateProductAsync(createDto);
    Console.WriteLine($"✓ Başarı: {product.Name} oluşturuldu (ID: {product.Id})");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"✗ Hata: {ex.Message}"); // Aynı isimde ürün var
}
```

#### Yöntem 2: Repository Aracılığıyla (Doğrudan)
```csharp
var product = new Product
{
    Name = "Dell Monitor",
    Description = "27 inç 144Hz monitor",
    Price = 499.99m,
    Stock = 20,
    CreatedDate = DateTime.UtcNow,
    IsActive = true
};

var createdProduct = await productRepository.AddAsync(product);
Console.WriteLine($"Ürün kaydedildi: {createdProduct.Id}");
```

### READ (Oku)

#### Tüm Ürünleri Getir
```csharp
var allProducts = await productService.GetAllProductsAsync();
if (allProducts.Count == 0)
{
    Console.WriteLine("Hiç ürün bulunamadı.");
    return;
}

foreach (var product in allProducts)
{
    Console.WriteLine($"- {product.Name}: {product.Price}₺");
}
```

#### ID ile Ürün Getir
```csharp
var productId = 1;
var product = await productService.GetProductByIdAsync(productId);

if (product == null)
{
    Console.WriteLine($"ID {productId} ile ürün bulunamadı.");
}
else
{
    Console.WriteLine($"Ürün Adı: {product.Name}");
    Console.WriteLine($"Fiyat: {product.Price}₺");
    Console.WriteLine($"Stok: {product.Stock}");
}
```

#### Adına Göre Ürün Getir
```csharp
var productName = "Lenovo Laptop";
var product = await productService.GetProductByNameAsync(productName);
// ...
```

#### Fiyat Aralığında Ürünleri Getir
```csharp
// 100 ₺ - 1000 ₺ arasındaki ürünler
var productsInRange = await productService.GetProductsByPriceRangeAsync(100, 1000);
Console.WriteLine($"Bulunan ürün: {productsInRange.Count}");
```

#### Şartlı Sorgulama (LINQ)
```csharp
// Depo'da 50'den fazla stok
var richStockProducts = await productRepository
    .FindAsync(p => p.Stock > 50 && p.IsActive);
```

### UPDATE (Güncelle)

```csharp
var updateDto = new ProductUpdateDto
{
    Id = 1,
    Name = "HP Pavilion Laptop",
    Description = "16GB RAM, 512GB SSD",
    Price = 899.99m,  // Fiyat artışı
    Stock = 40,       // Stok artışı
    IsActive = true
};

try
{
    var updatedProduct = await productService.UpdateProductAsync(updateDto);
    Console.WriteLine($"✓ Ürün güncellendi:");
    Console.WriteLine($"  Yeni Fiyat: {updatedProduct.Price}₺");
    Console.WriteLine($"  Yeni Stok: {updatedProduct.Stock}");
    Console.WriteLine($"  Güncelleme: {updatedProduct.UpdatedDate}");
}
catch (KeyNotFoundException)
{
    Console.WriteLine("Ürün bulunamadı.");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"İşlem hatası: {ex.Message}"); // Adı başka ürüne ait
}
```

### DELETE (Sil)

```csharp
var productIdToDelete = 5;
var isDeleted = await productService.DeleteProductAsync(productIdToDelete);

if (isDeleted)
{
    Console.WriteLine($"✓ Ürün silindi (ID: {productIdToDelete})");
}
else
{
    Console.WriteLine("Ürün bulunamadı veya silinemedi.");
}
```

---

## 🏗️ Repository Pattern Kullanımı

### Generic Repository ile İşlem

```csharp
// IRepository<T> aracılığıyla genel CRUD
public class InventoryService
{
    private readonly IRepository<Product> _repository;

    public InventoryService(IRepository<Product> repository)
    {
        _repository = repository;
    }

    // Tüm ürünleri say
    public async Task<int> GetTotalProductCount()
    {
        return await _repository.CountAsync();
    }

    // Varlığını kontrol et
    public async Task<bool> ProductExists(int id)
    {
        return await _repository.ExistsAsync(p => p.Id == id);
    }

    // Şarta göre sorgula
    public async Task<List<Product>> GetExpensiveProducts(decimal minPrice)
    {
        return await _repository.FindAsync(p => p.Price >= minPrice);
    }
}
```

### Product-Specific Repository İşlemleri

```csharp
// IProductRepository özel metodları
var lowStockProducts = await productRepository
    .GetLowStockProductsAsync(threshold: 20);

var activeProducts = await productRepository
    .GetActiveProductsAsync();

var byName = await productRepository
    .GetByNameAsync("Lenovo Laptop");

var byPrice = await productRepository
    .GetProductsByPriceRangeAsync(minPrice: 500, maxPrice: 1500);
```

---

## 📊 AutoMapper ile DTO Dönüştürme

### Entity → DTO Dönüştürme

```csharp
// Repository'den gelen Entity
var product = await productRepository.GetByIdAsync(1);

// Service'de AutoMapper ile DTO'ya dönüştür
var productDto = mapper.Map<ProductReadDto>(product);
Console.WriteLine(productDto.Name);
```

### DTO → Entity Dönüştürme

```csharp
// Gelen DTO verisi
var createDto = new ProductCreateDto 
{ 
    Name = "Ürün", 
    Price = 100 
};

// Entity'ye map et
var product = mapper.Map<Product>(createDto);
// CreatedDate otomatik ekleniyor
// IsActive otomatik true yapılıyor
```

### Özel Mapping Kuralları

```csharp
// MappingProfile.cs'de tanımlanmış
CreateMap<ProductCreateDto, Product>()
    .ForMember(dest => dest.CreatedDate, 
        opt => opt.MapFrom(_ => DateTime.UtcNow))
    .ForMember(dest => dest.IsActive, 
        opt => opt.MapFrom(_ => true));

// Kullanım
var entity = mapper.Map<Product>(createDto);
// CreatedDate'i otomatik ayarlanır
// IsActive'i otomatik true olur
```

---

## 🧪 Mock ile Unit Test Yazma

### Repository Mocking

```csharp
// Arrange - Mock repository oluştur
var mockRepository = new Mock<IProductRepository>();

// Repository'nin davranışını tanımla
mockRepository
    .Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(new Product { Id = 1, Name = "Test Ürün" });

// Act - Mock'u kullan
var result = await mockRepository.Object.GetByIdAsync(1);

// Assert - Doğrula
Assert.NotNull(result);
Assert.Equal("Test Ürün", result.Name);

// Method çağrılışını doğrula
mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
```

### Service Testing (Mapper + Mock)

```csharp
[Fact]
public async Task CreateProductAsync_ValidData_ReturnsProductDto()
{
    // Arrange
    var mapperConfig = new MapperConfiguration(cfg => 
        cfg.AddProfile<MappingProfile>());
    var mapper = mapperConfig.CreateMapper();
    
    var mockRepository = new Mock<IProductRepository>();
    var service = new ProductService(mockRepository.Object, mapper);

    var createDto = new ProductCreateDto 
    { 
        Name = "Test", 
        Price = 100 
    };

    mockRepository
        .Setup(r => r.GetByNameAsync("Test"))
        .ReturnsAsync((Product)null); // Aynı isim yok

    mockRepository
        .Setup(r => r.AddAsync(It.IsAny<Product>()))
        .ReturnsAsync(new Product 
        { 
            Id = 1, 
            Name = "Test", 
            CreatedDate = DateTime.UtcNow 
        });

    // Act
    var result = await service.CreateProductAsync(createDto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(1, result.Id);
    mockRepository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
}
```

### İstisnai Durumları Test Etme

```csharp
[Fact]
public async Task CreateProductAsync_DuplicateName_ThrowsException()
{
    // Arrange
    var mockRepository = new Mock<IProductRepository>();
    var mapper = new MapperConfiguration(cfg => 
        cfg.AddProfile<MappingProfile>()).CreateMapper();
    
    var service = new ProductService(mockRepository.Object, mapper);

    var createDto = new ProductCreateDto { Name = "Existing" };

    // Aynı isimde ürün var
    mockRepository
        .Setup(r => r.GetByNameAsync("Existing"))
        .ReturnsAsync(new Product { Id = 1, Name = "Existing" });

    // Act & Assert
    await Assert.ThrowsAsync<InvalidOperationException>(
        () => service.CreateProductAsync(createDto)
    );
}
```

---

## 🗄️ SQL Server Object Explorer Entegrasyonu

### Visual Studio 2022'de Bağlantı Kurma

```
1. View → SQL Server Object Explorer (Ctrl + \, Ctrl + S)
2. "Add SQL Server" simgesine (ikon) tıkla
3. Server name: "." veya "COMPUTERNAME\SQLEXPRESS"
4. Authentication: Windows Authentication
5. "Connect" tıkla
```

### Veritabanı Yapısını İnceleme

```
RepositoryCRUD (Database)
├── Tables
│   └── Products
│       ├── Columns
│       │   ├── Id (int, PK, Auto Increment)
│       │   ├── Name (nvarchar(200), Unique)
│       │   ├── Description (nvarchar(1000))
│       │   ├── Price (decimal(18,2))
│       │   ├── Stock (int)
│       │   ├── CreatedDate (datetime2)
│       │   ├── UpdatedDate (datetime2, nullable)
│       │   └── IsActive (bit, default 1)
│       └── Indexes
│           └── IX_Products_Name (Unique)
```

### SQL Sorgusu Aracılığıyla İnceleme

```sql
-- Tüm ürünleri göster
SELECT * FROM Products;

-- Düşük stoklu ürünler
SELECT * FROM Products WHERE Stock < 50 ORDER BY Stock ASC;

-- Fiyat aralığında ürünler
SELECT * FROM Products 
WHERE Price BETWEEN 100 AND 1000
ORDER BY Price DESC;

-- Aktif ürünlerin sayısı
SELECT COUNT(*) AS ActiveProductCount 
FROM Products 
WHERE IsActive = 1;

-- En son eklenen ürünler
SELECT TOP 5 * FROM Products 
ORDER BY CreatedDate DESC;

-- Güncellenen ürünler
SELECT * FROM Products 
WHERE UpdatedDate IS NOT NULL
ORDER BY UpdatedDate DESC;
```

### Verileri Görüntüleme ve Düzenleme

```
1. Object Explorer'da "Products" tablosuna sağ tıkla
2. "View Data" seç
3. İçerideki SQL düzenleyicide sorguları çalıştır
4. Inline olarak veri düzenle veya yeni veri ekle
```

---

## ✔️ Hata Yönetimi ve Validasyon

### Try-Catch Kullanımı

```csharp
try
{
    var product = await productService
        .CreateProductAsync(createDto);
    Console.WriteLine("✓ Başarılı");
}
catch (InvalidOperationException ex)
{
    // Aynı isimde ürün var
    Console.WriteLine($"Validasyon Hatası: {ex.Message}");
}
catch (DbUpdateException ex)
{
    // Veritabanı hatası
    Console.WriteLine($"Veritabanı Hatası: {ex.Message}");
}
catch (Exception ex)
{
    // Diğer hatalar
    Console.WriteLine($"Beklenmeyen Hata: {ex.Message}");
}
```

### Null Kontrolü

```csharp
var product = await productService.GetProductByIdAsync(999);

if (product == null)
{
    Console.WriteLine("Ürün bulunamadı");
    return;
}

// Güvenle kullan
Console.WriteLine(product.Name);
```

### Veri Validasyonu

```csharp
var createDto = new ProductCreateDto 
{ 
    Name = "", // Boş
    Price = -100, // Negatif
    Stock = -5 // Negatif
};

// Basit validasyon
if (string.IsNullOrWhiteSpace(createDto.Name))
{
    throw new ArgumentException("Ürün adı boş olamaz");
}

if (createDto.Price < 0)
{
    throw new ArgumentException("Fiyat negatif olamaz");
}

if (createDto.Stock < 0)
{
    throw new ArgumentException("Stok negatif olamaz");
}

// Veya Data Annotations [Required], [Range] vb.
```

---

## 🎯 Pratik Senaryo Örneği

### Senaryo: Ürün Envanterini Yönetme

```csharp
public class InventoryManager
{
    private readonly IProductService _productService;
    private readonly IProductRepository _repository;

    public InventoryManager(
        IProductService productService, 
        IProductRepository repository)
    {
        _productService = productService;
        _repository = repository;
    }

    // 1. Yeni ürün ekle
    public async Task AddNewProductAsync(ProductCreateDto dto)
    {
        try
        {
            var product = await _productService.CreateProductAsync(dto);
            Console.WriteLine($"✓ Ürün eklendi: {product.Name}");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("✗ Bu isimde ürün zaten var");
        }
    }

    // 2. Düşük stoklu ürünleri raporla
    public async Task ReportLowStockAsync(int threshold = 50)
    {
        var lowStockProducts = await _productService
            .GetLowStockProductsAsync(threshold);

        if (lowStockProducts.Count == 0)
        {
            Console.WriteLine("Düşük stoklu ürün yok.");
            return;
        }

        Console.WriteLine($"\n⚠️ {lowStockProducts.Count} ürün düşük stokta:");
        foreach (var product in lowStockProducts)
        {
            Console.WriteLine(
                $"  - {product.Name}: {product.Stock} birim");
        }
    }

    // 3. Satış sonrası stoku güncelle
    public async Task UpdateStockAfterSaleAsync(
        int productId, 
        int quantitySold)
    {
        var product = await _productService
            .GetProductByIdAsync(productId);

        if (product == null)
        {
            Console.WriteLine("Ürün bulunamadı");
            return;
        }

        var updateDto = new ProductUpdateDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock - quantitySold,
            IsActive = product.IsActive
        };

        var updated = await _productService
            .UpdateProductAsync(updateDto);
        Console.WriteLine(
            $"✓ Stok güncellendi: {updated.Stock} birim kaldı");
    }

    // 4. Ürüne indirim uygula ve stoğu artır
    public async Task ApplyPromotionAsync(
        int productId, 
        decimal discountPercent, 
        int additionalStock)
    {
        var product = await _productService
            .GetProductByIdAsync(productId);

        if (product == null) return;

        var newPrice = product.Price * (1 - discountPercent / 100);
        var newStock = product.Stock + additionalStock;

        var updateDto = new ProductUpdateDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = 
                $"{product.Description} - PROMOSYONda!",
            Price = newPrice,
            Stock = newStock,
            IsActive = true
        };

        await _productService.UpdateProductAsync(updateDto);
        Console.WriteLine(
            $"✓ {product.Name}: " +
            $"{discountPercent}% indirim uygulandı");
    }

    // 5. Satılmayan ürünleri devre dışı bırak
    public async Task DeactivateNonSellingProductsAsync()
    {
        var allProducts = await _productService
            .GetAllProductsAsync();

        var nonSelling = allProducts
            .Where(p => p.Stock > 100) // Çok stok
            .ToList();

        foreach (var product in nonSelling)
        {
            var updateDto = new ProductUpdateDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                IsActive = false // Devre dışı
            };

            await _productService.UpdateProductAsync(updateDto);
        }

        Console.WriteLine($"✓ {nonSelling.Count} ürün devre dışı");
    }
}
```

### Kullanım

```csharp
var manager = new InventoryManager(productService, productRepository);

// Yeni ürün ekle
await manager.AddNewProductAsync(new ProductCreateDto 
{ 
    Name = "Yeni Ürün", 
    Price = 99.99m, 
    Stock = 100 
});

// Düşük stoklu ürünleri kontrol et
await manager.ReportLowStockAsync(threshold: 50);

// Satış sonrası stoğu güncelle
await manager.UpdateStockAfterSaleAsync(
    productId: 1, 
    quantitySold: 10);

// Promosyon uygula
await manager.ApplyPromotionAsync(
    productId: 1, 
    discountPercent: 20, // %20 indirim
    additionalStock: 50);
```

---

## 📖 Özet

| İşlem | Method | Örnek |
|-------|--------|-------|
| Oluştur | `CreateAsync`, `AddAsync` | `await service.CreateProductAsync(dto)` |
| Oku | `GetByIdAsync`, `GetAllAsync` | `await service.GetProductByIdAsync(1)` |
| Güncelle | `UpdateAsync` | `await service.UpdateProductAsync(dto)` |
| Sil | `DeleteAsync` | `await service.DeleteProductAsync(1)` |
| Ara | `FindAsync`, `GetByNameAsync` | `await service.GetProductByNameAsync("Name")` |

---

## ✅ Checklist

- [ ] CRUD işlemlerini anladım
- [ ] Repository Pattern'i uyguladım
- [ ] AutoMapper ile DTO dönüştürme yapıldı
- [ ] Unit test'leri mock ile yazabiliyorum
- [ ] SQL Server Object Explorer'da veritabanını görebiliyorum
- [ ] Hata yönetimi en iyi uygulamalarını biliyorum

---

**Son Güncelleme:** 2026 | **Versiyon:** 1.0