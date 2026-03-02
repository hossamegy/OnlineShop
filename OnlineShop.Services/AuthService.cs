using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Core.Interfaces.Services;

namespace OnlineShop.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }
        public async ValueTask<User> Registration(User userRegister)
        {
            return await _authRepository.Registration(userRegister);
        }

    }
}
