using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;

namespace Alex_Home_Food.Business.Interfaces
{
    public interface IUserAddressService
    {
        Task<IEnumerable<UserAddressDto>> GetAllAddressesAsync();
        Task<UserAddressDto?> GetAddressByIdAsync(int id);
        Task<IEnumerable<UserAddressDto>> GetAddressesByUserIdAsync(int userId);
        Task<UserAddressDto?> GetPrimaryAddressByUserIdAsync(int userId);
        Task<UserAddressDto> CreateAddressAsync(UserAddressDto address);
        Task<UserAddressDto?> UpdateAddressAsync(UserAddressDto address);
        Task<bool> DeleteAddressAsync(int id);
        Task<bool> SetPrimaryAddressAsync(int userId, int addressId);
    }
}
