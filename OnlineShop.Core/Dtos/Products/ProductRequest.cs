using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Orders;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Entities.Reviews;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Dtos.Products
{
    public class ProductRequest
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
}
