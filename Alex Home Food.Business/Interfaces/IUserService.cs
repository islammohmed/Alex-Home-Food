using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;

namespace Alex_Home_Food.Business.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<UserDto?> GetUserWithAddressesAsync(int userId);
        Task<UserDto?> GetUserWithRolesAsync(int userId);
        Task<UserDto> CreateUserAsync(UserDto user);
        Task<UserDto?> UpdateUserAsync(UserDto user);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> IsEmailExistsAsync(string email);
        Task<bool> ValidateUserCredentialsAsync(string email, string password);
    }
}
