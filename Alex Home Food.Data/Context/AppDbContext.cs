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
        public DbSet<UserUserRole> UserUserRoles { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure UserUserRole many-to-many relationship
            modelBuilder.Entity<UserUserRole>()
                .HasKey(uur => new { uur.UserId, uur.UserRoleId });

            modelBuilder.Entity<UserUserRole>()
                .HasOne(uur => uur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(uur => uur.UserId);

            modelBuilder.Entity<UserUserRole>()
                .HasOne(uur => uur.UserRole)
                .WithMany()
                .HasForeignKey(uur => uur.UserRoleId);

            // Configure other relationships
            modelBuilder.Entity<Food>()
                .HasOne(f => f.Category)
                .WithMany(fc => fc.Foods)
                .HasForeignKey(f => f.CategoryId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Food)
                .WithMany()
                .HasForeignKey(oi => oi.FoodId);

            modelBuilder.Entity<UserAddress>()
                .HasOne<User>()
                .WithMany(u => u.Addresses)
                .HasForeignKey(ua => ua.UserId);
        }
    }
}
