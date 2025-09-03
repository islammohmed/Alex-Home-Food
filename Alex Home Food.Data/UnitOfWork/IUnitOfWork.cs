using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Data.Repositories.Interfaces;

namespace Alex_Home_Food.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IFoodRepository Foods { get; }
        IFoodCategoryRepository FoodCategories { get; }
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        IUserRepository Users { get; }
        IUserAddressRepository UserAddresses { get; }
        IUserRoleRepository UserRoles { get; }
        
        Task<int> SaveChangesAsync();
        int SaveChanges();
    }
}
