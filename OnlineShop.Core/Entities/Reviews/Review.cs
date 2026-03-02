using System.ComponentModel.DataAnnotations;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Entities.Users;

namespace OnlineShop.Core.Entities.Reviews
{
    public class Review : BaseEntity
    {
        [Key]
        public int ReviewID { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public int ProductID { get; set; }
        public Product Product { get; set; } = null!;

        public int UserID { get; set; }
        public User User { get; set; } = null!;
    }
}