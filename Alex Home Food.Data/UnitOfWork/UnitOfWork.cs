using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Data.Context;
using Alex_Home_Food.Data.Repositories.Implementations;
using Alex_Home_Food.Data.Repositories.Interfaces;

namespace Alex_Home_Food.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private bool _disposed = false;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        private IFoodRepository? _foods;
        public IFoodRepository Foods
        {
            get
            {
                return _foods ??= new FoodRepository(_context);
            }
        }

        private IFoodCategoryRepository? _foodCategories;
        public IFoodCategoryRepository FoodCategories
        {
            get
            {
                return _foodCategories ??= new FoodCategoryRepository(_context);
            }
        }

        private IOrderRepository? _orders;
        public IOrderRepository Orders
        {
            get
            {
                return _orders ??= new OrderRepository(_context);
            }
        }

        private IOrderItemRepository? _orderItems;
        public IOrderItemRepository OrderItems
        {
            get
            {
                return _orderItems ??= new OrderItemRepository(_context);
            }
        }

        private IUserRepository? _users;
        public IUserRepository Users
        {
            get
            {
                return _users ??= new UserRepository(_context);
            }
        }

        private IUserAddressRepository? _userAddresses;
        public IUserAddressRepository UserAddresses
        {
            get
            {
                return _userAddresses ??= new UserAddressRepository(_context);
            }
        }

        private IUserRoleRepository? _userRoles;
        public IUserRoleRepository UserRoles
        {
            get
            {
                return _userRoles ??= new UserRoleRepository(_context);
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
