using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Order.Infrastructure.Data.Extensions
{
    public static class DatabaseExtensions
    {
        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.Database.MigrateAsync().GetAwaiter().GetResult();
            await SeedAsync(context);
        }

        private static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            await SeedCustomerAsync(dbContext);
            await SeedProductAsync(dbContext);
        }

        private static async Task SeedCustomerAsync(ApplicationDbContext dbContext)
        {
            if(dbContext is not null)
            {
                if(!await dbContext.Customers.AnyAsync())
                {
                    await dbContext.Customers.AddRangeAsync(InitialData.Customers);
                    await dbContext.SaveChangesAsync();
                }
            }
        }

        private static async Task SeedProductAsync(ApplicationDbContext dbContext)
        {
            if (dbContext is not null)
            {
                if (!await dbContext.Products.AnyAsync())
                {
                    await dbContext.Products.AddRangeAsync(InitialData.Products);
                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
