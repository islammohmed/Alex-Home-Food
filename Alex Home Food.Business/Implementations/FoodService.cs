using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;
using Alex_Home_Food.Business.Interfaces;
using Alex_Home_Food.Data.UnitOfWork;
using Alex_Home_Food.Entity.Food;

namespace Alex_Home_Food.Business.Implementations
{
    public class FoodService : IFoodService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FoodService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FoodDto> AddFoodAsync(FoodDto foodDto)
        {
            var food = MapToEntity(foodDto);
            await _unitOfWork.Foods.AddAsync(food);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(food);
        }

        public async Task<bool> DeleteFoodAsync(int id)
        {
            var food = await _unitOfWork.Foods.GetByIdAsync(id);
            if (food == null) return false;

            _unitOfWork.Foods.DeleteAsync(food);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<FoodDto>> GetAllFoodsAsync()
        {
            var foods = await _unitOfWork.Foods.GetAllAsync();
            return foods.Select(MapToDto);
        }

        public async Task<FoodDto?> GetFoodByIdAsync(int id)
        {
            var food = await _unitOfWork.Foods.GetByIdAsync(id);
            return food != null ? MapToDto(food) : null;
        }

        public async Task<FoodDto?> UpdateFoodAsync(FoodDto foodDto)
        {
            var existingFood = await _unitOfWork.Foods.GetByIdAsync(foodDto.Id);
            if (existingFood == null) return null;

            existingFood.Name = foodDto.Name;
            existingFood.Description = foodDto.Description;
            existingFood.Price = foodDto.Price;
            existingFood.ImageUrl = foodDto.ImageUrl;

            _unitOfWork.Foods.UpdateAsync(existingFood);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(existingFood);
        }

        private static FoodDto MapToDto(Food food)
        {
            return new FoodDto
            {
                Id = food.Id,
                Name = food.Name ?? string.Empty,
                Description = food.Description ?? string.Empty,
                Price = food.Price,
                Category = food.Category?.Name ?? string.Empty,
                ImageUrl = food.ImageUrl ?? string.Empty
            };
        }

        private static Food MapToEntity(FoodDto dto)
        {
            return new Food
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl
                // Note: CategoryId should be set separately based on Category name
            };
        }
    }
}
