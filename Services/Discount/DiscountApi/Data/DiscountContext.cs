using DiscountApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscountApi.Data
{
    public class DiscountContext: DbContext
    {
        public DiscountContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }
        public DbSet<Coupon> Coupones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon { Id = 1, ProductName = "IPhone", Description = "IPhone 16", Amount = 140 },
                new Coupon { Id = 2, ProductName = "Samsung25", Description = "Samsung 25", Amount = 120 }
            );
        }
    }
}
