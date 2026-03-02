using OnlineShop.Core.Entities.Carts;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Core.Interfaces.Services;
using OnlineShop.Infrastructure.Persistance;

namespace OnlineShop.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        {

            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async ValueTask<Cart> AddItemToUserCartAsync(int userID, int productId, int quantity)
        {
            // ✅ Validate product exists before adding
            var product = await _productRepository.GetProductByIdAsync(productId)
                ?? throw new Exception($"Product {productId} not found");

            if (!product.IsAvailable)
                throw new Exception("Product is not available");

            if (product.StockQuantity < quantity)
                throw new Exception("Insufficient stock");

            return await _cartRepository.AddItemToUserCartAsync(userID, productId, quantity);
        }

        public async ValueTask<Cart> GetCartByUserIdAsync(int userId)
        {
            return await _cartRepository.GetCartByUserIdAsync(userId);
        }
    }
}
