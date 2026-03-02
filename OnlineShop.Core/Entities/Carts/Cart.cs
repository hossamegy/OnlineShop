using OnlineShop.Core.Entities.Users;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Carts
{
    public class Cart : BaseEntity
    {
        [Key]
        public int CartID { get; set; }
        public int UserID { get; set; }
        public User User { get; set; } = null!;                               
        public ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
    }
}