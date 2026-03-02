using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Products
{
    public class ProductImage
    {
        [Key]
        public int ImageID { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public int ProductID { get; set; }
        public Product Product { get; set; } = null!;
    }
}