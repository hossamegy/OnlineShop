
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;

namespace OnlineShop.Core.Interfaces.Repository
{
    public interface IRoleRepository
    {
        ValueTask<Role> GetByRoleTypeAsync(Roles roleType);
    }
}
