using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;

namespace Alex_Home_Food.Business.Interfaces
{
    public interface IOrderItemService
    {
        Task<IEnumerable<OrderItemDto>> GetAllOrderItemsAsync();
        Task<OrderItemDto?> GetOrderItemByIdAsync(int id);
        Task<OrderItemDto?> GetOrderItemWithFoodAsync(int orderItemId);
        Task<IEnumerable<OrderItemDto>> GetOrderItemsByOrderIdAsync(int orderId);
        Task<IEnumerable<OrderItemDto>> GetOrderItemsByFoodIdAsync(int foodId);
        Task<OrderItemDto> CreateOrderItemAsync(OrderItemDto orderItem);
        Task<OrderItemDto?> UpdateOrderItemAsync(OrderItemDto orderItem);
        Task<bool> DeleteOrderItemAsync(int id);
    }
}
