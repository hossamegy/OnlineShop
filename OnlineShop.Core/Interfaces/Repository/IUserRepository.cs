
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;

namespace OnlineShop.Core.Interfaces.Repository
{
    public interface IUserRepository
    {
        ValueTask<IEnumerable<User>> GetAllUsersAync();
        ValueTask<User> GetUserByIdAsync(int id);
        ValueTask<User> GetUserByEmailAsync(string email);
        ValueTask <User>AddUserAsync(User user);
        ValueTask <User>UpdateUserAsync(User user);
        ValueTask DeleteUserAsync(int id);
    }
}
