

using Microsoft.EntityFrameworkCore;
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Infrastructure.Persistance.Data;

namespace OnlineShop.Infrastructure.Persistance
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<User> _entity;
        public UserRepository(AppDbContext context)
        {
            _context = context;
            _entity = _context.Set<User>();

        }
        public async ValueTask<IEnumerable<User>> GetAllUsersAync()
        {

            var result = await _entity.Include(u => u.Roles).ToListAsync();
            if (result == null)
            {
                throw new Exception("No users found.");
            }
            return result;
        }

        public async ValueTask<User> AddUserAsync(User user)
        {
            var result = await _entity.AddAsync(user);
            if (result == null)
            {
                throw new Exception("Failed to add user.");
            }
            await _context.SaveChangesAsync();

            return user;
        }

        public ValueTask DeleteUserAsync(int id)
        {
            throw new NotImplementedException();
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
