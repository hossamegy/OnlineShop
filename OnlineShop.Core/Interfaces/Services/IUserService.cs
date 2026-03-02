using OnlineShop.Core.Entities.Users;


namespace OnlineShop.Core.Interfaces.Services
{
    public interface IUserService
    {
        ValueTask<IEnumerable<User>> GetAllUsersAync();
        ValueTask<User> GetUserByIdAsync(int id);
        ValueTask<User> GetUserByEmailAsync(string email);
        ValueTask<User> AddUserAsync(User user);
        ValueTask<User> UpdateUserAsync(User user);
        ValueTask DeleteUserAsync(int id);
    }
}
