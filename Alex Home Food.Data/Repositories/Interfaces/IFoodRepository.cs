using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Entity.Food;

namespace Alex_Home_Food.Data.Repositories.Interfaces
{
    public interface IFoodRepository : IGenericRepository<Food>
    {
        Task<IEnumerable<Food>> GetAvailableFoodsAsync();
        Task<IEnumerable<Food>> GetFoodsByCategoryAsync(int categoryId);
        Task<IEnumerable<Food>> SearchFoodsByNameAsync(string name);
    }
}
