
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _Repository;
        public UserService(IUserRepository Repository)
        { 
            _Repository = Repository;
        }
        public async ValueTask<User> AddUserAsync(User user)
        {
            return await _Repository.AddUserAsync(user);
        }

        public ValueTask DeleteUserAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async ValueTask<IEnumerable<User>> GetAllUsersAync()
        {
            return await _Repository.GetAllUsersAync();
        }

        public ValueTask<User> GetUserByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public ValueTask<User> GetUserByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public ValueTask<User> UpdateUserAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
