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
    public class OrderItemService : IOrderItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderItemDto>> GetAllOrderItemsAsync()
        {
            var orderItems = await _unitOfWork.OrderItems.GetAllAsync();
            return orderItems.Select(MapToDto);
        }

        public async Task<OrderItemDto?> GetOrderItemByIdAsync(int id)
        {
            var orderItem = await _unitOfWork.OrderItems.GetByIdAsync(id);
            return orderItem != null ? MapToDto(orderItem) : null;
        }

        public async Task<OrderItemDto?> GetOrderItemWithFoodAsync(int orderItemId)
        {
            var orderItem = await _unitOfWork.OrderItems.GetOrderItemWithFoodAsync(orderItemId);
            return orderItem != null ? MapToDtoWithFood(orderItem) : null;
        }

        public async Task<IEnumerable<OrderItemDto>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            var orderItems = await _unitOfWork.OrderItems.GetOrderItemsByOrderIdAsync(orderId);
            return orderItems.Select(MapToDto);
        }

        public async Task<IEnumerable<OrderItemDto>> GetOrderItemsByFoodIdAsync(int foodId)
        {
            var orderItems = await _unitOfWork.OrderItems.GetOrderItemsByFoodIdAsync(foodId);
            return orderItems.Select(MapToDto);
        }

        public async Task<OrderItemDto> CreateOrderItemAsync(OrderItemDto orderItemDto)
        {
            var orderItem = MapToEntity(orderItemDto);
            await _unitOfWork.OrderItems.AddAsync(orderItem);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(orderItem);
        }

        public async Task<OrderItemDto?> UpdateOrderItemAsync(OrderItemDto orderItemDto)
        {
            var existingOrderItem = await _unitOfWork.OrderItems.GetByIdAsync(orderItemDto.Id);
            if (existingOrderItem == null) return null;

            existingOrderItem.Quantity = orderItemDto.Quantity;
            existingOrderItem.Price = orderItemDto.Price;

            _unitOfWork.OrderItems.UpdateAsync(existingOrderItem);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(existingOrderItem);
        }

        public async Task<bool> DeleteOrderItemAsync(int id)
        {
            var orderItem = await _unitOfWork.OrderItems.GetByIdAsync(id);
            if (orderItem == null) return false;

            _unitOfWork.OrderItems.DeleteAsync(orderItem);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static OrderItemDto MapToDto(OrderItem orderItem)
        {
            return new OrderItemDto
            {
                Id = orderItem.Id,
                OrderId = orderItem.OrderId,
                FoodId = orderItem.FoodId,
                FoodName = string.Empty, // Will be populated if Food is loaded
                Quantity = orderItem.Quantity,
                Price = orderItem.Price
            };
        }

        private static OrderItemDto MapToDtoWithFood(OrderItem orderItem)
        {
            var dto = MapToDto(orderItem);
            dto.FoodName = orderItem.Food?.Name ?? string.Empty;
            return dto;
        }

        private static OrderItem MapToEntity(OrderItemDto dto)
        {
            return new OrderItem
            {
                Id = dto.Id,
                OrderId = dto.OrderId,
                FoodId = dto.FoodId,
                Quantity = dto.Quantity,
                Price = dto.Price
            };
        }
    }
}
