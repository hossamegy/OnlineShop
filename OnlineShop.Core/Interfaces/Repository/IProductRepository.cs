
using OnlineShop.Core.Entities.Products;

namespace OnlineShop.Core.Interfaces.Repository
{
    public interface IProductRepository
    {
        ValueTask<IEnumerable<Product>> GetAllProductsAync();
        ValueTask<Product> GetProductByIdAsync(int id);
        ValueTask<Product> AddProductAsync(Product product);
        ValueTask<Product> UpdateProductAsync(Product product);
        ValueTask DeleteProductAsync(int id);
    }
}
