using Microsoft.AspNetCore.Mvc;
using OnlineShop.ApiResponses;
using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService, IProductService productService)
        {
            _cartService = cartService;
        }
        [HttpPost("User/Add")]
        public async ValueTask<IActionResult> AddItemToUserCartAsync(int userId, int productId, int quantity)
        {
            var cart = await _cartService.AddItemToUserCartAsync(userId, productId, quantity);
       
            return Ok(ApiResponse.Success(cart));
        }


        [HttpGet("User/Get/{userId}")]
        public async ValueTask<IActionResult> GetCartByUserIdAsync(int userId)
        {
            // ✅ Returns cart with full product details inside each CartItem
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            return Ok(ApiResponse.Success(cart));
        }

    }
}
