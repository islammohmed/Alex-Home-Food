using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Data.Context;
using Alex_Home_Food.Data.Repositories.Interfaces;
using Alex_Home_Food.Entity.Food;
using Microsoft.EntityFrameworkCore;

namespace Alex_Home_Food.Data.Repositories.Implementations
{
    public class FoodCategoryRepository : GenericRepository<FoodCategory>, IFoodCategoryRepository
    {
        private readonly AppDbContext _context;
        
        public FoodCategoryRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<FoodCategory?> GetCategoryWithFoodsAsync(int categoryId)
        {
            return await _context.FoodCategories
                .Include(c => c.Foods)
                .FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<IEnumerable<FoodCategory>> GetCategoriesWithFoodsAsync()
        {
            return await _context.FoodCategories
                .Include(c => c.Foods)
                .ToListAsync();
        }

        public async Task<FoodCategory?> GetCategoryByNameAsync(string name)
        {
            return await _context.FoodCategories
                .FirstOrDefaultAsync(c => c.Name == name);
        }
    }
}
