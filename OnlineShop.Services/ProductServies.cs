
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Services
{
    public class ProductServies : IProductService
    {
        private readonly IProductRepository _repository;
        public ProductServies(IProductRepository repository)
        {
            _repository = repository;
        }

        //###########################################################################
                                  /*Commands Operatios*/
        //###########################################################################
        public async ValueTask<Product> AddProductAsync(Product product) => await _repository.AddProductAsync(product);
        public async ValueTask DeleteProductAsync(int id) => await _repository.DeleteProductAsync(id);
        public ValueTask<Product> UpdateProductAsync(Product product) => _repository.UpdateProductAsync(product);


        //###########################################################################
                                   /*Queries Operatios*/
        //###########################################################################
        public async ValueTask<IEnumerable<Product>> GetAllProductsAync() => await _repository.GetAllProductsAync();
        public async ValueTask<Product> GetProductByIdAsync(int id) => await _repository.GetProductByIdAsync(id);

    }
}
