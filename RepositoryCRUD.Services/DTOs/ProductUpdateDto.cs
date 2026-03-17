namespace RepositoryCRUD.Services.DTOs;

/// <summary>
/// Ürün Update DTO - Ürün güncellenirken kullanılan model
/// </summary>
public class ProductUpdateDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
    
    public bool IsActive { get; set; }
}
