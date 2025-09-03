using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.Data.UnitOfWork;
using Alex_Home_Food.Entity.User;

namespace Alex_Home_Food.Business.Implementations
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserRoleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<UserRoleDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.UserRoles.GetAllAsync();
            return roles.Select(MapToDto);
        }

        public async Task<UserRoleDto?> GetRoleByIdAsync(int id)
        {
            var role = await _unitOfWork.UserRoles.GetByIdAsync(id);
            return role != null ? MapToDto(role) : null;
        }

        public async Task<UserRoleDto?> GetRoleByNameAsync(string roleName)
        {
            var role = await _unitOfWork.UserRoles.GetRoleByNameAsync(roleName);
            return role != null ? MapToDto(role) : null;
        }

        public async Task<IEnumerable<UserRoleDto>> GetRolesByUserIdAsync(int userId)
        {
            var roles = await _unitOfWork.UserRoles.GetRolesByUserIdAsync(userId);
            return roles.Select(MapToDto);
        }

        public async Task<UserRoleDto> CreateRoleAsync(UserRoleDto roleDto)
        {
            var role = MapToEntity(roleDto);
            await _unitOfWork.UserRoles.AddAsync(role);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(role);
        }

        public async Task<UserRoleDto?> UpdateRoleAsync(UserRoleDto roleDto)
        {
            var existingRole = await _unitOfWork.UserRoles.GetByIdAsync(roleDto.Id);
            if (existingRole == null) return null;

            existingRole.RoleName = roleDto.RoleName;

            _unitOfWork.UserRoles.UpdateAsync(existingRole);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(existingRole);
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _unitOfWork.UserRoles.GetByIdAsync(id);
            if (role == null) return false;

            _unitOfWork.UserRoles.DeleteAsync(role);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsRoleExistsAsync(string roleName)
        {
            return await _unitOfWork.UserRoles.IsRoleExistsAsync(roleName);
        }

        public async Task<bool> AssignRoleToUserAsync(int userId, int roleId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            var role = await _unitOfWork.UserRoles.GetByIdAsync(roleId);
            
            if (user == null || role == null) return false;

            // Check if user already has this role
            var existingUserRoles = await _unitOfWork.UserRoles.GetRolesByUserIdAsync(userId);
            if (existingUserRoles.Any(r => r.Id == roleId)) return false;

            var userUserRole = new UserUserRole
            {
                UserId = userId,
                UserRoleId = roleId
            };

            // Note: You'll need to add UserUserRole repository to UnitOfWork
            // For now, this is a placeholder implementation
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
        {
            // Note: You'll need to implement removal logic with UserUserRole repository
            // For now, this is a placeholder implementation
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static UserRoleDto MapToDto(UserRole role)
        {
            return new UserRoleDto
            {
                Id = role.Id,
                RoleName = role.RoleName ?? string.Empty
            };
        }

        private static UserRole MapToEntity(UserRoleDto dto)
        {
            return new UserRole
            {
                Id = dto.Id,
                RoleName = dto.RoleName
            };
        }
    }
}
