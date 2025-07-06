using Microsoft.EntityFrameworkCore;
using waves_project.Models;

namespace waves_project.AppDbContext
{
    public class dbcontext : DbContext
    {
        public dbcontext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>().HasData(new Admin
            {
                Id = 1,
                UserName = "admin",
                Password = "admin"
            });
            base.OnModelCreating(modelBuilder);
        }


        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<ProductSize> ProductSizes { get; set; }
        public DbSet<OrderItemSize> OrderItemSizes { get; set; }
        public DbSet<Email> Emails { get; set; }

    }
}
