using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.Data.UnitOfWork;
using Alex_Home_Food.Entity.Order;

namespace Alex_Home_Food.Business.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();
            return orders.Select(MapToDto);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            return order != null ? MapToDto(order) : null;
        }

        public async Task<OrderDto?> GetOrderWithItemsAsync(int orderId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(orderId);
            return order != null ? MapToDtoWithItems(order) : null;
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserIdAsync(int userId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
            return orders.Select(MapToDto);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status)
        {
            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                var orders = await _unitOfWork.Orders.GetOrdersByStatusAsync(orderStatus);
                return orders.Select(MapToDto);
            }
            return new List<OrderDto>();
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByDateRangeAsync(startDate, endDate);
            return orders.Select(MapToDto);
        }

        public async Task<OrderDto> CreateOrderAsync(OrderDto orderDto)
        {
            var order = MapToEntity(orderDto);
            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(order);
        }

        public async Task<OrderDto?> UpdateOrderAsync(OrderDto orderDto)
        {
            var existingOrder = await _unitOfWork.Orders.GetByIdAsync(orderDto.Id);
            if (existingOrder == null) return null;

            if (Enum.TryParse<OrderStatus>(orderDto.Status, true, out var status))
            {
                existingOrder.Status = status;
            }
            existingOrder.DeliveryAddress = orderDto.DeliveryAddress;

            _unitOfWork.Orders.UpdateAsync(existingOrder);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(existingOrder);
        }

        public async Task<OrderDto?> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return null;

            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                order.Status = orderStatus;
                _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                return MapToDto(order);
            }
            return null;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null) return false;

            _unitOfWork.Orders.DeleteAsync(order);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                UserName = order.User?.Name ?? string.Empty,
                Status = order.Status.ToString(),
                OrderDate = order.OrderDate,
                DeliveryAddress = order.DeliveryAddress
            };
        }

        private static OrderDto MapToDtoWithItems(Order order)
        {
            var dto = MapToDto(order);
            dto.Items = order.Items?.Select(item => new OrderItemDto
            {
                Id = item.Id,
                OrderId = item.OrderId,
                FoodId = item.FoodId,
                FoodName = item.Food?.Name ?? string.Empty,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList();
            return dto;
        }

        private static Order MapToEntity(OrderDto dto)
        {
            var order = new Order
            {
                Id = dto.Id,
                UserId = dto.UserId,
                OrderDate = dto.OrderDate,
                DeliveryAddress = dto.DeliveryAddress
            };

            if (Enum.TryParse<OrderStatus>(dto.Status, true, out var status))
            {
                order.Status = status;
            }

            return order;
        }
    }
}
