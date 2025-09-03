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
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return users.Select(MapToDto);
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _unitOfWork.Users.GetUserByEmailAsync(email);
            return user != null ? MapToDto(user) : null;
        }

        public async Task<UserDto?> GetUserWithAddressesAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithAddressesAsync(userId);
            return user != null ? MapToDtoWithAddresses(user) : null;
        }

        public async Task<UserDto?> GetUserWithRolesAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetUserWithRolesAsync(userId);
            return user != null ? MapToDtoWithRoles(user) : null;
        }

        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            var user = MapToEntity(userDto);
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(user);
        }

        public async Task<UserDto?> UpdateUserAsync(UserDto userDto)
        {
            var existingUser = await _unitOfWork.Users.GetByIdAsync(userDto.Id);
            if (existingUser == null) return null;

            existingUser.Name = userDto.Name;
            existingUser.Email = userDto.Email;
            // Note: Password update should be handled separately with proper hashing

            _unitOfWork.Users.UpdateAsync(existingUser);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(existingUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return false;

            _unitOfWork.Users.DeleteAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _unitOfWork.Users.IsEmailExistsAsync(email);
        }

        public async Task<bool> ValidateUserCredentialsAsync(string email, string password)
        {
            var user = await _unitOfWork.Users.GetUserByEmailAsync(email);
            if (user == null) return false;
            
            // Note: In production, use proper password hashing (bcrypt, Argon2, etc.)
            return user.Password == password;
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Password = string.Empty // Never expose password
            };
        }

        private static UserDto MapToDtoWithAddresses(User user)
        {
            var dto = MapToDto(user);
            dto.Addresses = user.Addresses?.Select(a => new UserAddressDto
            {
                Id = a.Id,
                UserId = a.UserId,
                AddressLine = a.AddressLine ?? string.Empty,
                City = a.City ?? string.Empty,
                State = a.State ?? string.Empty,
                IsPrimary = a.IsPrimary
            }).ToList();
            return dto;
        }

        private static UserDto MapToDtoWithRoles(User user)
        {
            var dto = MapToDto(user);
            dto.Roles = user.UserRoles?.Select(ur => ur.UserRole?.RoleName ?? string.Empty).ToList();
            return dto;
        }

        private static User MapToEntity(UserDto dto)
        {
            return new User
            {
                Id = dto.Id,
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password // Note: Hash password before saving in production
            };
        }
    }
}
