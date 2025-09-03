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
    public class UserAddressRepository : GenericRepository<UserAddress>, IUserAddressRepository
    {
        private readonly AppDbContext _context;
        
        public UserAddressRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserAddress>> GetAddressesByUserIdAsync(int userId)
        {
            return await _context.UserAddresses
                .Where(ua => ua.UserId == userId)
                .ToListAsync();
        }

        public async Task<UserAddress?> GetPrimaryAddressByUserIdAsync(int userId)
        {
            return await _context.UserAddresses
                .Where(ua => ua.UserId == userId && ua.IsPrimary)
                .FirstOrDefaultAsync();
        }

        public async Task SetPrimaryAddressAsync(int userId, int addressId)
        {
            // Reset all addresses for the user to not primary
            var userAddresses = await _context.UserAddresses
                .Where(ua => ua.UserId == userId)
                .ToListAsync();

            foreach (var address in userAddresses)
            {
                address.IsPrimary = false;
            }

            // Set the specified address as primary
            var primaryAddress = userAddresses.FirstOrDefault(ua => ua.Id == addressId);
            if (primaryAddress != null)
            {
                primaryAddress.IsPrimary = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}
