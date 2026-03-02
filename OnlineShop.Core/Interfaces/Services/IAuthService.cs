
using OnlineShop.Core.Entities.Users;

namespace OnlineShop.Core.Interfaces.Services
{
    public interface IAuthService
    {
        ValueTask<User> Registration(User userRegister);
    }
}
