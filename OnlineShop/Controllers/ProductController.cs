using Microsoft.AspNetCore.Mvc;
using OnlineShop.ApiResponses;
using OnlineShop.Core.Dtos.Products;
using OnlineShop.Core.Entities.Products;
using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // POST: api/v1/Product/Add
        [HttpPost("Add")]
        public async ValueTask<IActionResult> AddProduct(ProductRequest product)
        {
            var ProductDto = new Product()
            {
               ProductName = product.ProductName,
                Brand = product.Brand,
                CategoryName = product.CategoryName,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Description = product.Description,
                IsAvailable = product.IsAvailable,
                ProductImages = product.ProductImages

            };
            var newPoduct = await _productService.AddProductAsync(ProductDto);
            return Ok(ApiResponse.Success(newPoduct));
        }

        // Delete: api/v1/Product/Delete/id
        [HttpDelete("Delete/{id}")]
        public async ValueTask<IActionResult> DeleteProductById(int id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok(ApiResponse.Success(id));
        }

        // Update: api/v1/Product/Update/id
        [HttpPut("Update/{id}")]
        public async ValueTask<IActionResult> UpdateProductById(int id, ProductRequest product)
        {
            var existingProduct = await _productService.GetProductByIdAsync(id);
                existingProduct.ProductName = product.ProductName;
                existingProduct.Brand = product.Brand;
                existingProduct.CategoryName = product.CategoryName;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.Description = product.Description;
                existingProduct.IsAvailable = product.IsAvailable;
                existingProduct.ProductImages = product.ProductImages;
           
            var updatedProduct = await _productService.UpdateProductAsync(existingProduct);
            return Ok(ApiResponse.Success(updatedProduct));
        }

        // Get: api/v1/Product/All
        [HttpGet("All")]
        public async ValueTask<IActionResult> GetAllProducts()
        {
            var newPoduct = await _productService.GetAllProductsAync();
            return Ok(ApiResponse.Success(newPoduct));
        }

        // Get: api/v1/Product/id
        [HttpGet("{id}")]
        public async ValueTask<IActionResult> GetProductById(int id)
        {
            var existingProduct = await _productService.GetProductByIdAsync(id);
            return Ok(ApiResponse.Success(existingProduct));
        }
    }
}
