using OnlineShop.Core.Entities;
using OnlineShop.Core.Entities.Products;
using System.ComponentModel.DataAnnotations;

public class Product : BaseEntity
{
    [Key]
    public int ProductID { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; } = true;

    public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}