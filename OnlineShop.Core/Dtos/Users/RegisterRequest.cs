
using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Orders;
using OnlineShop.Core.Entities.Reviews;
using OnlineShop.Core.Entities.Users;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Dtos.Users
{
    public class RegisterRequest
    {
        [Key]
        public int UserID { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? ProfilePictureUrl { get; set; }
    
    }
}
