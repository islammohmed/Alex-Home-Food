using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Entity.User;

namespace Alex_Home_Food.Data.Repositories.Interfaces
{
    public interface IUserRoleRepository : IGenericRepository<UserRole>
    {
        Task<UserRole?> GetRoleByNameAsync(string roleName);
        Task<IEnumerable<UserRole>> GetRolesByUserIdAsync(int userId);
        Task<bool> IsRoleExistsAsync(string roleName);
    }
}
