using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Alex_Home_Food.Data.Context;
using Alex_Home_Food.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Alex_Home_Food.Data.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task<IEnumerable<T>> GetAllAsync()=> await _dbSet.ToListAsync();
        

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)=>
            await _dbSet.Where(predicate).ToListAsync();
        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public void UpdateAsync(T entity) => _dbSet.Update(entity);


        void IGenericRepository<T>.DeleteAsync(T entity)=> _dbSet.Remove(entity);

        async Task IGenericRepository<T>.SaveChangesAsync()=> await _context.SaveChangesAsync(); 
        public async Task AddAsync(T entity)=> await _dbSet.AddAsync(entity);
    }
}
