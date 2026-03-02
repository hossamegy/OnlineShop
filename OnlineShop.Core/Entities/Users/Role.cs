
using OnlineShop.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OnlineShop.Core.Entities.Users
{
    public class Role : BaseEntity
    {
        [Key]
        public int RoleID { get; set; }
        public Roles RoleType { get; set; } = Roles.Guest;
        [JsonIgnore] 
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}