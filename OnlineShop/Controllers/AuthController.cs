using Microsoft.AspNetCore.Mvc;
using OnlineShop.Core.Dtos.Users;
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("Registration")]
        public async ValueTask<IActionResult> Registration (RegisterRequest userRegistr)
        {
            var registerUser = new User()
            {
                UserID = userRegistr.UserID,
                FirstName = userRegistr.FirstName,
                LastName = userRegistr.LastName,
                Email = userRegistr.Email,
                PasswordHash = userRegistr.Password,      
                Phone = userRegistr.Phone,
                ProfilePictureUrl = userRegistr.ProfilePictureUrl
            };

            var users = await _authService.Registration(registerUser);

            return Ok();
        }

        [HttpGet]
        public async ValueTask<IActionResult> Login(RegisterRequest userRegistr)
        {
            return Ok();
        }
    }
}
