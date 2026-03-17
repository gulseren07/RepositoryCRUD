using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using RepositoryCRUD.App;
using RepositoryCRUD.Data.Context;
using RepositoryCRUD.Services;
using RepositoryCRUD.Services.DTOs;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Konfigürasyon dosyasını yükle
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Servisleri konfigüre et
var serviceProvider = ServiceConfiguration.ConfigureServices(configuration);
var serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

// DbContext'i al ve veritabanını oluştur/güncelle
using (var dbScope = serviceScopeFactory.CreateScope())
{
    var dbContext = dbScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    Console.WriteLine("=== DB INFO ===");
    Console.WriteLine("Provider: " + dbContext.Database.ProviderName);
    Console.WriteLine("Connection: " + dbContext.Database.GetConnectionString());
    Console.WriteLine("DB Name: " + dbContext.Database.GetDbConnection().Database);
    Console.WriteLine("================");

    await dbContext.Database.MigrateAsync();
}

Console.WriteLine("Veritabanı şeması oluşturuluyor...");
    try
    {
        // Veritabanı var mı kontrol et, yoksa oluştur
        
        Console.WriteLine("✓ Veritabanı ve şema başarıyla hazırlandı!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Veritabanı hatası: {ex.Message}");
        throw;
    }


// CRUD işlemlerini gerçekleştir
using (var scope = serviceScopeFactory.CreateScope())
{
    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

    Console.WriteLine("\n=== REPOSITORY PATTERN CRUD İŞLEMLERİ ===\n");

    // CREATE - Yeni ürün oluştur
    Console.WriteLine("1. CREATE - Yeni ürün ekleme:");
    try
    {
        var newProduct = new ProductCreateDto
        {
            Name = "Lenovo Laptop",
            Description = "Yüksek performanslı dizüstü bilgisayar",
            Price = 1299.99m,
            Stock = 50
        };

        var createdProduct = await productService.CreateProductAsync(newProduct);
        Console.WriteLine($"   ✓ Ürün oluşturuldu: {createdProduct.Name} (ID: {createdProduct.Id})");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"   ✗ Hata: {ex.Message}");
    }

    // CREATE - Daha fazla ürün ekle
    try
    {
        var products = new[]
        {
            new ProductCreateDto { Name = "USB-C Kablo", Description = "Hızlı şarj kablosu", Price = 29.99m, Stock = 100 },
            new ProductCreateDto { Name = "Mouse Pad", Description = "Kurumsal mouse pad", Price = 19.99m, Stock = 200 },
            new ProductCreateDto { Name = "Monitor", Description = "32 inç 4K monitor", Price = 599.99m, Stock = 25 },
        };

        foreach (var product in products)
        {
            var created = await productService.CreateProductAsync(product);
            Console.WriteLine($"   ✓ Ürün oluşturuldu: {created.Name} (ID: {created.Id})");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"   ✗ Hata: {ex.Message}");
    }

    // READ - Tüm ürünleri listele
    Console.WriteLine("\n2. READ - Tüm ürünleri listeleme:");
    var allProducts = await productService.GetAllProductsAsync();
    Console.WriteLine($"   Toplam {allProducts.Count} ürün bulundu:");
    foreach (var product in allProducts)
    {
        Console.WriteLine($"   - {product.Name} (Fiyat: {product.Price}₺, Stok: {product.Stock})");
    }

    // READ - Id ile ürün getir
    Console.WriteLine("\n3. READ - ID ile ürün getirme:");
    if (allProducts.Count > 0)
    {
        var productById = await productService.GetProductByIdAsync(allProducts.First().Id);
        if (productById != null)
        {
            Console.WriteLine($"   ✓ Bulunan ürün: {productById.Name}");
            Console.WriteLine($"     Açıklama: {productById.Description}");
            Console.WriteLine($"     Fiyat: {productById.Price}₺");
            Console.WriteLine($"     Stok: {productById.Stock}");
        }
    }

    // READ - Ada göre ürün getir
    Console.WriteLine("\n4. READ - Ada göre ürün getirme:");
    var productByName = await productService.GetProductByNameAsync("Lenovo Laptop");
    if (productByName != null)
    {
        Console.WriteLine($"   ✓ Bulunan ürün: {productByName.Name} (ID: {productByName.Id})");
    }

    // READ - Fiyat aralığına göre ürün getir
    Console.WriteLine("\n5. READ - Fiyat aralığına göre ürünleri listeleme (0-500₺):");
    var productsByPrice = await productService.GetProductsByPriceRangeAsync(0, 500);
    foreach (var product in productsByPrice)
    {
        Console.WriteLine($"   - {product.Name}: {product.Price}₺");
    }

    // READ - Düşük stoklu ürünleri getir
    Console.WriteLine("\n6. READ - Düşük stoklu ürünleri listeleme (stok < 30):");
    var lowStockProducts = await productService.GetLowStockProductsAsync(30);
    if (lowStockProducts.Count > 0)
    {
        foreach (var product in lowStockProducts)
        {
            Console.WriteLine($"   - {product.Name} (Stok: {product.Stock})");
        }
    }
    else
    {
        Console.WriteLine("   Düşük stoklu ürün yok.");
    }

    // UPDATE - Ürünü güncelle
    Console.WriteLine("\n7. UPDATE - Ürün güncelleme:");
    if (allProducts.Count > 0)
    {
        var productToUpdate = allProducts.First();
        var updateDto = new ProductUpdateDto
        {
            Id = productToUpdate.Id,
            Name = productToUpdate.Name,
            Description = "Güncellenmiş açıklama - indirim döneminde",
            Price = productToUpdate.Price * 0.9m, // %10 indirim
            Stock = productToUpdate.Stock + 20,
            IsActive = true
        };

        var updatedProduct = await productService.UpdateProductAsync(updateDto);
        Console.WriteLine($"   ✓ Ürün güncellendi:");
        Console.WriteLine($"     Yeni Fiyat: {updatedProduct.Price}₺");
        Console.WriteLine($"     Yeni Stok: {updatedProduct.Stock}");
        Console.WriteLine($"     Güncelleme Tarihi: {updatedProduct.UpdatedDate}");
    }

    // READ - Güncellenmiş verileri kontrol et
    Console.WriteLine("\n8. READ - Güncellenmiş veri kontrolü:");
    var updatedAll = await productService.GetAllProductsAsync();
    Console.WriteLine($"   Güncel ürün sayısı: {updatedAll.Count}");

    // DELETE - Ürün sil
    Console.WriteLine("\n9. DELETE - Ürün silme:");
    if (updatedAll.Count > 0)
    {
        var lastProduct = updatedAll.Last();
        var isDeleted = await productService.DeleteProductAsync(lastProduct.Id);
        if (isDeleted)
        {
            Console.WriteLine($"   ✓ Ürün silindi: {lastProduct.Name}");
        }
    }

    // READ - Final kontrol
    Console.WriteLine("\n10. FINAL KONTROL - Son ürünler:");
    var finalProducts = await productService.GetAllProductsAsync();
    Console.WriteLine($"   Kalan ürün sayısı: {finalProducts.Count}");
    foreach (var product in finalProducts)
    {
        Console.WriteLine($"   - {product.Name}");
    }

    // Git aktif ürünleri listele
    Console.WriteLine("\n11. AKTİF ÜRÜNLER:");
    var activeProducts = await productService.GetActiveProductsAsync();
    Console.WriteLine($"   Aktif ürün sayısı: {activeProducts.Count}");
}

Console.WriteLine("\n=== Program Tamamlandı ===");
Console.WriteLine("Veritabanında MSSQL'de RepositoryCRUD isimli database'de veriler işlenmiştir.");
Console.WriteLine("Devam etmek için bir tuşa basın...");
Console.ReadKey();
