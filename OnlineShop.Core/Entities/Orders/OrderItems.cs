
using OnlineShop.Core.Entities.Products;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Orders
{
    public class OrderItems
    {
        [Key]
        public int OrderItemsID { get; set; }
        public int OrderID { get; set; }
        public Order? Order { get; set; }
        public int ProductID { get; set; }
        public Product? Product { get; set; } 
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
