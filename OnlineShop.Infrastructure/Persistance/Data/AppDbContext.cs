

using Microsoft.EntityFrameworkCore;
using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Orders;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Entities.Reviews;
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;

namespace OnlineShop.Infrastructure.Persistance.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {
           
        }
        // User Tables
        public DbSet<User> User { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<User> Users { get; set; }

        // Review Tables
        public DbSet<Review> Review { get; set; }

        // Product Tables
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductImage> ProductImage { get; set; }

        // Cart Tables
        public DbSet<Cart> Cart { get; set; }
        public DbSet<CartItems> CartItems { get; set; }

        // Order Tables
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           

            modelBuilder.Entity<Product>()
                 .Property(p => p.Price)
                 .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItems>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Role>().HasData(
                    new Role { RoleID = 1, RoleType = Roles.Guest },
                    new Role { RoleID = 2, RoleType = Roles.Customer },
                    new Role { RoleID = 3, RoleType = Roles.Admin },
                    new Role { RoleID = 4, RoleType = Roles.Manager }
                );

            // existing config...
            modelBuilder.Entity<User>()
                .HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>(c => c.UserID);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Roles)
                .WithMany(r => r.Users)
                .UsingEntity(j => j.ToTable("UserRoles"));

            // Product filter + all its dependents
            modelBuilder.Entity<Product>()
                .HasQueryFilter(p => !p.IsDeleted);

            modelBuilder.Entity<CartItems>()
                .HasQueryFilter(ci => !ci.Product.IsDeleted);   // ✅ matches Product filter

            modelBuilder.Entity<ProductImage>()
                .HasQueryFilter(pi => !pi.Product.IsDeleted);   // ✅ matches Product filter

            modelBuilder.Entity<Review>()
                .HasQueryFilter(r => !r.Product.IsDeleted);     // ✅ matches Product filter

            // Order filter + its dependents
            modelBuilder.Entity<Order>()
                .HasQueryFilter(o => !o.IsDeleted);

            modelBuilder.Entity<OrderItems>()
                .HasQueryFilter(oi => !oi.Order!.IsDeleted); 
        }
    }
}
