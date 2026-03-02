using Microsoft.EntityFrameworkCore;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Infrastructure.Persistance.Data;


namespace OnlineShop.Infrastructure.Persistance
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Product> _entity;
        public ProductRepository(AppDbContext context)
        {
           _context = context;
           _entity = _context.Set<Product>();
        }
        //###########################################################################
                                   /*Commands Operatios*/
        //###########################################################################
        public async ValueTask<Product> AddProductAsync(Product product)
        {
            var  added =  await _entity.AddAsync(product); 
            await _context.SaveChangesAsync();
            return product;
        }

        public async ValueTask DeleteProductAsync(int id)
        {
            var product = _entity.Find(id);
            var deleted = _entity.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async ValueTask<Product> UpdateProductAsync(Product product)
        {
             var updated = _entity.Update(product);
             await _context.SaveChangesAsync();
             return product;
        }

        //###########################################################################
                                     /*Queries Operatios*/
        //###########################################################################
        public async ValueTask<IEnumerable<Product>> GetAllProductsAync() 
                        => await _entity.Include(p => p.ProductImages).ToListAsync();
        public async ValueTask<Product> GetProductByIdAsync(int id) 
                        => await _entity.FindAsync(id);

    }
}
