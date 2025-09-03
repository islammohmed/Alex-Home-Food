using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Data.Context;
using Alex_Home_Food.Data.Repositories.Interfaces;
using Alex_Home_Food.Entity.Order;
using Microsoft.EntityFrameworkCore;

namespace Alex_Home_Food.Data.Repositories.Implementations
{
    public class OrderItemRepository : GenericRepository<OrderItem>, IOrderItemRepository
    {
        private readonly AppDbContext _context;
        
        public OrderItemRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            return await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .Include(oi => oi.Food)
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByFoodIdAsync(int foodId)
        {
            return await _context.OrderItems
                .Where(oi => oi.FoodId == foodId)
                .Include(oi => oi.Food)
                .ToListAsync();
        }

        public async Task<OrderItem?> GetOrderItemWithFoodAsync(int orderItemId)
        {
            return await _context.OrderItems
                .Include(oi => oi.Food)
                .FirstOrDefaultAsync(oi => oi.Id == orderItemId);
        }
    }
}
