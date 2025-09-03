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
    public class FoodRepository : GenericRepository<Food>, IFoodRepository
    {
        private readonly AppDbContext _context;
        public FoodRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Food>> GetAvailableFoodsAsync()
        {
            return await _context.Foods
                .Where(f => f.IsAvailable)
                .ToListAsync();
        }

        public async Task<IEnumerable<Food>> GetFoodsByCategoryAsync(int categoryId)
        {
            return await _context.Foods
                .Where(f => f.CategoryId == categoryId)
                .Include(f => f.Category) 
                .ToListAsync();
        }

        public async Task<IEnumerable<Food>> SearchFoodsByNameAsync(string name)
        {
            return await _context.Foods
                .Where(f => f.Name!.Contains(name))
                .ToListAsync();
        }
    }
}
