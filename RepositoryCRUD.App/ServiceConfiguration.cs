using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryCRUD.Data.Context;
using RepositoryCRUD.Data.Repositories;
using RepositoryCRUD.Services;
using RepositoryCRUD.Services.Mapping;

namespace RepositoryCRUD.App;

/// <summary>
/// Dependency Injection ve konfigürasyon kurulumu
/// </summary>
public class ServiceConfiguration
{
    public static IServiceProvider ConfigureServices(IConfiguration configuration)
    {
        var services = new ServiceCollection();

        // DbContext konfigürasyonu - MSSQL veya InMemory
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        bool useInMemory = string.IsNullOrEmpty(connectionString) || connectionString.Contains("InMemory");
        
        if (useInMemory)
        {
            // InMemory database (test için)
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("RepositoryCRUD"));
            Console.WriteLine("📊 InMemory Database kullanılıyor (test modu)");
        }
        else
        {
            // MSSQL Server
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            Console.WriteLine("🗄️  SQL Server bağlantısı kuruldu");
        }

        // Repository pattern kayıt
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Service kayıt
        services.AddScoped<IProductService, ProductService>();

        // AutoMapper konfigürasyonu
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        services.AddSingleton(mapperConfig.CreateMapper());

        return services.BuildServiceProvider(validateScopes: false);
    }
}
