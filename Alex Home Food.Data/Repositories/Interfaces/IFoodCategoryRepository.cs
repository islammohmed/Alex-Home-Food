using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Entity.Food;

namespace Alex_Home_Food.Data.Repositories.Interfaces
{
    public interface IFoodCategoryRepository : IGenericRepository<FoodCategory>
    {
        Task<FoodCategory?> GetCategoryWithFoodsAsync(int categoryId);
        Task<IEnumerable<FoodCategory>> GetCategoriesWithFoodsAsync();
        Task<FoodCategory?> GetCategoryByNameAsync(string name);
    }
}
