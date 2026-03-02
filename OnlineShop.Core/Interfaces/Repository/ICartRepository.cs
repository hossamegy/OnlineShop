using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Products;

namespace OnlineShop.Core.Interfaces.Repository
{
    public interface ICartRepository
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
