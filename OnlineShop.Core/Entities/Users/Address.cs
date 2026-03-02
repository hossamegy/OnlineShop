using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Core.Entities.Users
{
    public class Address
    {
        [Key]
        public int AddressID { get; set; }

        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }

        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;

        public int UserID { get; set; }
        public User User { get; set; } = null!;
    }
}