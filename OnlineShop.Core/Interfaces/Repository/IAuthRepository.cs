

using OnlineShop.Core.Dtos.Users;
using OnlineShop.Core.Entities.Users;

namespace OnlineShop.Core.Interfaces.Repository
{
    public interface IAuthRepository
    {
        ValueTask<User> Registration(User userRegister);
    }
}
