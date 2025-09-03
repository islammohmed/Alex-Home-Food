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
    public class UserAddressService : IUserAddressService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserAddressService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<UserAddressDto>> GetAllAddressesAsync()
        {
            var addresses = await _unitOfWork.UserAddresses.GetAllAsync();
            return addresses.Select(MapToDto);
        }

        public async Task<UserAddressDto?> GetAddressByIdAsync(int id)
        {
            var address = await _unitOfWork.UserAddresses.GetByIdAsync(id);
            return address != null ? MapToDto(address) : null;
        }

        public async Task<IEnumerable<UserAddressDto>> GetAddressesByUserIdAsync(int userId)
        {
            var addresses = await _unitOfWork.UserAddresses.GetAddressesByUserIdAsync(userId);
            return addresses.Select(MapToDto);
        }

        public async Task<UserAddressDto?> GetPrimaryAddressByUserIdAsync(int userId)
        {
            var address = await _unitOfWork.UserAddresses.GetPrimaryAddressByUserIdAsync(userId);
            return address != null ? MapToDto(address) : null;
        }

        public async Task<UserAddressDto> CreateAddressAsync(UserAddressDto addressDto)
        {
            var address = MapToEntity(addressDto);
            await _unitOfWork.UserAddresses.AddAsync(address);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(address);
        }

        public async Task<UserAddressDto?> UpdateAddressAsync(UserAddressDto addressDto)
        {
            var existingAddress = await _unitOfWork.UserAddresses.GetByIdAsync(addressDto.Id);
            if (existingAddress == null) return null;

            existingAddress.AddressLine = addressDto.AddressLine;
            existingAddress.City = addressDto.City;
            existingAddress.State = addressDto.State;
            existingAddress.IsPrimary = addressDto.IsPrimary;

            _unitOfWork.UserAddresses.UpdateAsync(existingAddress);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(existingAddress);
        }

        public async Task<bool> DeleteAddressAsync(int id)
        {
            var address = await _unitOfWork.UserAddresses.GetByIdAsync(id);
            if (address == null) return false;

            _unitOfWork.UserAddresses.DeleteAsync(address);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetPrimaryAddressAsync(int userId, int addressId)
        {
            try
            {
                await _unitOfWork.UserAddresses.SetPrimaryAddressAsync(userId, addressId);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static UserAddressDto MapToDto(UserAddress address)
        {
            return new UserAddressDto
            {
                Id = address.Id,
                UserId = address.UserId,
                AddressLine = address.AddressLine ?? string.Empty,
                City = address.City ?? string.Empty,
                State = address.State ?? string.Empty,
                IsPrimary = address.IsPrimary
            };
        }

        private static UserAddress MapToEntity(UserAddressDto dto)
        {
            return new UserAddress
            {
                Id = dto.Id,
                UserId = dto.UserId,
                AddressLine = dto.AddressLine,
                City = dto.City,
                State = dto.State,
                IsPrimary = dto.IsPrimary
            };
        }
    }
}
