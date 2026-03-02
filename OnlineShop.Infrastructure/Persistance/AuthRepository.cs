
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;
using OnlineShop.Core.Interfaces.Repository;

namespace OnlineShop.Infrastructure.Persistance
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        public AuthRepository(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }



        public async ValueTask<User> Registration(User user)
        {
            var role = await _roleRepository.GetByRoleTypeAsync(Roles.Customer);

            user.AssignRole(role);

            var registardUser = await _userRepository.AddUserAsync(user);

            return registardUser;
        }
    }
}
    
