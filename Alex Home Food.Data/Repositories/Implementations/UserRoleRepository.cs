using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Data.Context;
using Alex_Home_Food.Data.Repositories.Interfaces;
using Alex_Home_Food.Entity.User;
using Microsoft.EntityFrameworkCore;

namespace Alex_Home_Food.Data.Repositories.Implementations
{
    public class UserRoleRepository : GenericRepository<UserRole>, IUserRoleRepository
    {
        private readonly AppDbContext _context;
        
        public UserRoleRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<UserRole?> GetRoleByNameAsync(string roleName)
        {
            return await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.RoleName == roleName);
        }

        public async Task<IEnumerable<UserRole>> GetRolesByUserIdAsync(int userId)
        {
            return await _context.UserUserRoles
                .Where(uur => uur.UserId == userId)
                .Select(uur => uur.UserRole!)
                .ToListAsync();
        }

        public async Task<bool> IsRoleExistsAsync(string roleName)
        {
            return await _context.UserRoles
                .AnyAsync(ur => ur.RoleName == roleName);
        }
    }
}
