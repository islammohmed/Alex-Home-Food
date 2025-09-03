using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Business.DTOs;

namespace Alex_Home_Food.Business.Interfaces
{
    public interface IFoodService
    {
        Task<IEnumerable<FoodDto>> GetAllFoodsAsync();
        Task<FoodDto?> GetFoodByIdAsync(int id);
        Task<FoodDto> AddFoodAsync(FoodDto food);
        Task<FoodDto?> UpdateFoodAsync(FoodDto food);
        Task<bool> DeleteFoodAsync(int id);
    }
}
