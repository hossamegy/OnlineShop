using Microsoft.AspNetCore.Mvc;

using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserController : ControllerBase
    {
        private ILogger<UserController> _logger;
        private readonly IUserService _userService;
        public UserController(IUserService userService) 
        {
            _userService = userService;
        }

  

        [HttpGet("All")]
        public async ValueTask<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAync();
            return Ok(users);
        }


    }
}
