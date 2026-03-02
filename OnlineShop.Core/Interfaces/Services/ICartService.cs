using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Products;

namespace OnlineShop.Core.Interfaces.Services
{
    public interface ICartService
    {
        // ###################################################
        // Command Operations
        // ###################################################

        ValueTask<Cart> AddItemToUserCartAsync(int userID, int productId, int quantity);

        // ###################################################
        // Query Operations
        // ###################################################
        ValueTask<Cart> GetCartByUserIdAsync(int userId);
    }
}
