using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Entity.Order;

namespace Alex_Home_Food.Data.Repositories.Interfaces
{
    public interface IOrderItemRepository : IGenericRepository<OrderItem>
    {
        Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId);
        Task<IEnumerable<OrderItem>> GetOrderItemsByFoodIdAsync(int foodId);
        Task<OrderItem?> GetOrderItemWithFoodAsync(int orderItemId);
    }
}
