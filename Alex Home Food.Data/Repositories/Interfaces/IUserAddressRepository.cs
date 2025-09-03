using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Entity.User;

namespace Alex_Home_Food.Data.Repositories.Interfaces
{
    public interface IUserAddressRepository : IGenericRepository<UserAddress>
    {
        Task<IEnumerable<UserAddress>> GetAddressesByUserIdAsync(int userId);
        Task<UserAddress?> GetPrimaryAddressByUserIdAsync(int userId);
        Task SetPrimaryAddressAsync(int userId, int addressId);
    }
}
