
using Microsoft.EntityFrameworkCore;
using OnlineShop.Core.Entities.Users;
using OnlineShop.Core.Enums;
using OnlineShop.Core.Interfaces.Repository;
using OnlineShop.Infrastructure.Persistance.Data;

namespace OnlineShop.Core.Infrastructure.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Role> _entity;
        public RoleRepository(AppDbContext context)
        {
            _context = context;
            _entity = _context.Set<Role>();
        }
        public async ValueTask<Role> GetByRoleTypeAsync(Roles roleType)
        {
            var existRoleType = await _entity.FirstOrDefaultAsync(r => r.RoleType == roleType);

            return existRoleType;
        }

    }
}
