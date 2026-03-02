using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Orders
{
    public class Order : BaseEntity
    {
        [Key]
        public int OrderID { get; set; }

        public int UserID { get; set; }
        public User User { get; set; } = null!;

        public int OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }

        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

        public ICollection<OrderItems> OrderItems { get; set; } = new List<OrderItems>();
    }
}