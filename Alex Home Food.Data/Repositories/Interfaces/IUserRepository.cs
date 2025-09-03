using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Entity.User;

namespace Alex_Home_Food.Data.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserWithAddressesAsync(int userId);
        Task<User?> GetUserWithRolesAsync(int userId);
        Task<bool> IsEmailExistsAsync(string email);
    }
}
