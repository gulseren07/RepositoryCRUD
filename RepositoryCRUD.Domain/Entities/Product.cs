namespace RepositoryCRUD.Domain.Entities;

/// <summary>
/// Ürün Entity Modeli - Veritabanında saklanacak veri yapısı
/// </summary>
public class Product
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
    
    public DateTime CreatedDate { get; set; }
    
    public DateTime? UpdatedDate { get; set; }
    
    public bool IsActive { get; set; } = true;
}
