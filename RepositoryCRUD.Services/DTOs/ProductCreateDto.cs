namespace RepositoryCRUD.Services.DTOs;

/// <summary>
/// Ürün Create DTO - Yeni ürün oluştururken kullanılan model
/// </summary>
public class ProductCreateDto
{
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
}
