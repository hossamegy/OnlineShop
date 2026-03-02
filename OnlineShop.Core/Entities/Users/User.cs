using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Orders;
using OnlineShop.Core.Entities.Reviews;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Users
{
    public class User : BaseEntity
    {
        [Key]
        public int UserID { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastLogin { get; set; }

        public ICollection<Role> Roles { get; set; } = new List<Role>();
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public Cart? Cart { get; set; }

        public void AssignRole(Role role)
        {
            Roles.Add(role);
        }
    }
}