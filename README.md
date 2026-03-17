# Repository Pattern ve CRUD İşlemleri - Entity Framework Core

Bu proje, C# ile Entity Framework Core kullanarak **Repository Pattern**, **AutoMapper**, ve **Unit Testing** ile CRUD işlemlerinin nasıl yapılacağını gösterir. MSSQL veritabanı ile gerçek veri işlemleri yapılan kapsamlı bir örnektir.

## 📁 Proje Yapısı

```
RepositoryCRUD/
├── RepositoryCRUD.Domain/          # Entity modelleri
│   └── Entities/
│       └── Product.cs
├── RepositoryCRUD.Data/            # Data access layer
│   ├── Context/
│   │   └── ApplicationDbContext.cs
│   └── Repositories/
│       ├── IRepository.cs           # Generic repository interface
│       ├── Repository.cs            # Generic repository implementation
│       ├── IProductRepository.cs    # Product-specific interface
│       └── ProductRepository.cs     # Product-specific implementation
├── RepositoryCRUD.Services/        # Business logic layer
│   ├── DTOs/
│   │   ├── ProductReadDto.cs
│   │   ├── ProductCreateDto.cs
│   │   └── ProductUpdateDto.cs
│   ├── Mapping/
│   │   └── MappingProfile.cs        # AutoMapper configuration
│   └── ProductService.cs
├── RepositoryCRUD.Tests/           # Unit tests
│   ├── ProductRepositoryTests.cs
│   └── ProductServiceTests.cs
└── RepositoryCRUD.App/             # Console uygulaması
    ├── appsettings.json            # Database konfigürasyonu
    ├── ServiceConfiguration.cs     # Dependency injection
    └── Program.cs                  # CRUD operasyonları
```

## 🏗️ Mimarinin Temel Bileşenleri

### 1. **Domain Layer (Entity Modelleri)**
- Veritabanında depolanacak veri yapılarını tanımlar
- `Product` entity örneği

### 2. **Data Layer (Repository Pattern)**
- **Generic IRepository<T>**: Tüm entity'ler için genel CRUD işlemleri
- **Generic Repository<T>**: Temel CRUD metodlarının implementasyonu
- **IProductRepository & ProductRepository**: Product-specific işlemler

**Repository Methods:**
- `GetAllAsync()` - Tüm kayıtları getir
- `GetByIdAsync(id)` - ID'ye göre kayıt getir
- `FindAsync(predicate)` - Şartlı sorgulama
- `AddAsync(entity)` - Yeni kayıt ekle
- `UpdateAsync(entity)` - Kaydı güncelle
- `DeleteAsync(id)` - Kaydı sil
- `ExistsAsync(predicate)` - Varlık kontrolü
- `CountAsync()` - Kayıt sayısını döndür

### 3. **Services Layer (Business Logic)**
- **DTOs (Data Transfer Objects)**: Veri aktarım modelleri
  - `ProductReadDto`: Veritabanından okunan veriler
  - `ProductCreateDto`: Yeni ürün oluşturma
  - `ProductUpdateDto`: Ürün güncelleme

- **AutoMapper**: Entity ↔ DTO dönüştürmeleri
- **ProductService**: Business logic ve validation

### 4. **Tests Layer**
- **Moq**: Repository ve dependency mocking
- **xUnit**: Test framework
- **ProductRepositoryTests**: Repository testleri
- **ProductServiceTests**: Service testleri (Mapper ve Mock ile)

## ⚙️ İlk Kurulum

### 1. Entity Framework Core Tools Yükle
```powershell
dotnet tool install --global dotnet-ef
```

### 2. Bağlantı Dizesini Yapılandır
`appsettings.json` dosyasında MSSQL bağlantısı:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

**Bağlantı parametreleri:**
- `Server=.` - Local SQL Server (. = localhost)
- `Database=RepositoryCRUD` - Veritabanı ismi
- `Integrated Security=true` - Windows Authentication
- `TrustServerCertificate=true` - SSL sertifikası doğrulaması devre dışı

**Farklı senaryolar:**
```json
// Named instance ile
"Server=.\\SQLEXPRESS;Database=RepositoryCRUD;Integrated Security=true;TrustServerCertificate=true;"

// Kullanıcı adı ve şifre ile
"Server=.;Database=RepositoryCRUD;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"

// Remote server
"Server=192.168.1.100;Database=RepositoryCRUD;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

### 3. Migration Oluştur ve Uygula

#### Migration Oluştur:
```powershell
cd RepositoryCRUD.Data
dotnet ef migrations add InitialCreate -s ../RepositoryCRUD.App
```

#### Migration'ı Veritabanına Uygula:
```powershell
dotnet ef database update -s ../RepositoryCRUD.App
```

**Not:** Migration'lar otomatik olarak program çalıştığında da uygulanır (`await dbContext.Database.MigrateAsync()`).

## 🚀 Uygulamayı Çalıştırma

### Ana Aplikasyon (CRUD Demo)
```powershell
cd RepositoryCRUD.App
dotnet run
```

Program çalıştığında:
1. Veritabanını oluşturur/günceller
2. Sample ürünler ekler
3. CRUD işlemlerini gerçekleştirir
4. Tüm işlemlerin sonuçlarını konsola yazdırır

### Testleri Çalıştırma
```powershell
cd RepositoryCRUD.Tests
dotnet test
```

Test çıktısı:
```
Test Run Successful.
Total tests: 20
     Passed: 20
     Failed: 0
```

## 📊 CRUD İşlemleri Örneği

### CREATE (Oluştur)
```csharp
var createDto = new ProductCreateDto
{
    Name = "Lenovo Laptop",
    Description = "Yüksek performanslı",
    Price = 1299.99m,
    Stock = 50
};

var product = await productService.CreateProductAsync(createDto);
Console.WriteLine($"Ürün oluşturuldu: {product.Name}");
```

### READ (Oku)
```csharp
// Tüm ürünler
var allProducts = await productService.GetAllProductsAsync();

// ID ile
var product = await productService.GetProductByIdAsync(1);

// Ada göre
var product = await productService.GetProductByNameAsync("Laptop");

// Fiyat aralığında
var products = await productService.GetProductsByPriceRangeAsync(100, 500);

// Düşük stokuluları
var lowStock = await productService.GetLowStockProductsAsync(50);

// Aktif ürünleri
var active = await productService.GetActiveProductsAsync();
```

### UPDATE (Güncelle)
```csharp
var updateDto = new ProductUpdateDto
{
    Id = 1,
    Name = "Updated Laptop",
    Price = 999.99m,
    Stock = 100,
    IsActive = true
};

var updated = await productService.UpdateProductAsync(updateDto);
```

### DELETE (Sil)
```csharp
bool deleted = await productService.DeleteProductAsync(1);
```

## 🧪 Unit Testing ve Mock Örnekleri

### Repository Mock Örneği
```csharp
var mockRepository = new Mock<IProductRepository>();

mockRepository
    .Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(new Product { Id = 1, Name = "Test" });

var result = await mockRepository.Object.GetByIdAsync(1);
```

### Service Test ile AutoMapper ve Mock
```csharp
// Service testinde mapper kullanımı
var config = new MapperConfiguration(cfg => 
    cfg.AddProfile<MappingProfile>());
var mapper = config.CreateMapper();

var mockRepository = new Mock<IProductRepository>();
var service = new ProductService(mockRepository.Object, mapper);

// Gerçek mapping ile test
var product = new Product { Name = "Test" };
mockRepository
    .Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(product);

var result = await service.GetProductByIdAsync(1);
Assert.Equal("Test", result.Name); // DTO'ya dönüştürülmüş
```

## 🗄️ SQL Server Object Explorer ile Bağlantı

### Visual Studio 2022'de:

1. **View → SQL Server Object Explorer** (veya Ctrl + \, Ctrl + S)
2. **SQL Server'a Bağlan**
   - "+" simgesine tıkla
   - Server name: `.` (local) veya `COMPUTERNAME\SQLEXPRESS`
   - Authentication: Windows
   - "Connect" tıkla

3. **Veritabanını göz at:**
   ```
   Databases
   └── RepositoryCRUD
       └── Tables
           └── Products
   ```

4. **Verileri İncelemek:**
   - `Products` tablosuna sağ tıkla
   - **View Data** seç
   - CRUD işlemlerinin sonuçlarını gör

## 📝 AutoMapper Konfigürasyonu

```csharp
// İki yönlü mapping (Entity ↔ ReadDto)
CreateMap<Product, ProductReadDto>()
    .ReverseMap();

// Create DTO → Entity (özel mappings)
CreateMap<ProductCreateDto, Product>()
    .ForMember(dest => dest.CreatedDate, 
        opt => opt.MapFrom(_ => DateTime.UtcNow));

// Update DTO → Entity
CreateMap<ProductUpdateDto, Product>()
    .ForMember(dest => dest.UpdatedDate,
        opt => opt.MapFrom(_ => DateTime.UtcNow));
```

## 🔍 Database Migration Komutları

```powershell
# Migration listesi görüntüle
dotnet ef migrations list -s ../RepositoryCRUD.App

# Son migration'ı geri al
dotnet ef migrations remove -s ../RepositoryCRUD.App

# Spesifik migration'a geri dön
dotnet ef database update InitialCreate -s ../RepositoryCRUD.App

# Kill all pooled connections (SQL Server)
ALTER DATABASE RepositoryCRUD SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE RepositoryCRUD;
ALTER DATABASE RepositoryCRUD SET MULTI_USER;
```

## ✅ Checklist - Adım Adım Çalıştırma

- [ ] MSSQL Server yüklü ve çalışıyor
- [ ] `dotnet tool install --global dotnet-ef` (EF Tools)
- [ ] `appsettings.json` bağlantı dizesi doğru
- [ ] `dotnet ef migrations add InitialCreate -s ../RepositoryCRUD.App`
- [ ] `dotnet ef database update -s ../RepositoryCRUD.App`
- [ ] `cd RepositoryCRUD.App && dotnet run`
- [ ] SQL Server Object Explorer'da veritabanı görüntüleme
- [ ] `cd RepositoryCRUD.Tests && dotnet test`

## 🎯 Öğrenme Hedefleri

✓ Entity Framework Core ile MSSQL integrasyon  
✓ Generic Repository Pattern implementasyonu  
✓ Entity ↔ DTO dönüştürmeleri (AutoMapper)  
✓ Unit Testing (Moq ile mocking)  
✓ Dependency Injection ve Service Layer  
✓ Database migrations ve SQL Server bağlantısı  
✓ CRUD operasyonları (Create, Read, Update, Delete)  

## 📚 Kaynaklar

- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [AutoMapper Documentation](https://automapper.org/)
- [Moq Framework](https://github.com/moq/moq4)
- [xUnit Testing Framework](https://xunit.net/)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)

---

**Geliştirici:** C# & .NET öğrenenleri  
**Son Güncellenme:** 2026  
**Versiyon:** 1.0
