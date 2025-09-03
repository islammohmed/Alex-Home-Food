using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;

namespace Alex_Home_Food.Business.Interfaces
{
    public interface IUserRoleService
    {
        Task<IEnumerable<UserRoleDto>> GetAllRolesAsync();
        Task<UserRoleDto?> GetRoleByIdAsync(int id);
        Task<UserRoleDto?> GetRoleByNameAsync(string roleName);
        Task<IEnumerable<UserRoleDto>> GetRolesByUserIdAsync(int userId);
        Task<UserRoleDto> CreateRoleAsync(UserRoleDto role);
        Task<UserRoleDto?> UpdateRoleAsync(UserRoleDto role);
        Task<bool> DeleteRoleAsync(int id);
        Task<bool> IsRoleExistsAsync(string roleName);
        Task<bool> AssignRoleToUserAsync(int userId, int roleId);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);
    }
}
