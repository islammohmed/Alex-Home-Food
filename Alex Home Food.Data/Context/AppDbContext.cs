using Alex_Home_Food.Entity.Food;
using Alex_Home_Food.Entity.Order;
using Alex_Home_Food.Entity.User;
using Microsoft.EntityFrameworkCore;

namespace Alex_Home_Food.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Food> Foods { get; set; }
        public DbSet<FoodCategory> FoodCategories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
