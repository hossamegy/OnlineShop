using Microsoft.EntityFrameworkCore;
using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Infrastructure.Persistance.Data;

namespace OnlineShop.Infrastructure.Persistance
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Cart> _entity;
        public CartRepository(AppDbContext context)
        {
            
            _context = context;
            _entity = _context.Set<Cart>();
        }

        public async ValueTask<Cart> AddItemToUserCartAsync(int userID, int productId, int quantity)
        {
            var userCart = await _entity
                .Include(cart => cart.CartItems)
                    .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(cart => cart.UserID == userID);

            if (userCart is null)
            {
                userCart = new Cart { UserID = userID };
                await _entity.AddAsync(userCart);
                await _context.SaveChangesAsync();
            }

            var existingItem = userCart.CartItems
                .FirstOrDefault(item => item.ProductID == productId);

            if (existingItem is not null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                userCart.CartItems.Add(new CartItems
                {
                    CartID = userCart.CartID,
                    ProductID = productId,
                    Quantity = quantity
                });
            }

            await _context.SaveChangesAsync();
            return userCart;
        }
        public async ValueTask<Cart> GetCartByUserIdAsync(int userId)
        {
            var userCart = await _entity
                .Include(cart => cart.CartItems)
                    .ThenInclude(item => item.Product)          // ✅ loads product data
                        .ThenInclude(p => p.ProductImages)      // ✅ loads product images too
                .FirstOrDefaultAsync(cart => cart.UserID == userId);

            return userCart;
        }



    }
}
