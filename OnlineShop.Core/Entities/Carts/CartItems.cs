using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Carts
{
    public class CartItems
    {
        [Key]
        public int CartItemID { get; set; }

        public int CartID { get; set; }
        public Cart Cart { get; set; } = null!;    

        public int ProductID { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
