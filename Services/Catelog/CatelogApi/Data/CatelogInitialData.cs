using CatelogApi.Models;
using Marten;
using Marten.Schema;

namespace CatelogApi.Data
{
    public class CatelogInitialData : IInitialData
    {
        public async Task Populate(IDocumentStore store, CancellationToken cancellation)
        {
            using var session = store.LightweightSession();

            if(await session.Query<Product>().AnyAsync())
            {
                return;
            }
            session.Store<Product>(GetPreConfiguredProducts());
            await session.SaveChangesAsync();
        }

        private static IEnumerable<Product> GetPreConfiguredProducts() => new List<Product>()
        {
            new Product()
            {
                Id = Guid.NewGuid(),
                Name = "IPhone",
                Description = "IPhone product",
                Category = new List<string>{"SmartPhone"},
                Price = 19000.00M,
                ImageFile = "iphone.jpg"
            },
            new Product()
            {
                Id = Guid.NewGuid(),
                Name = "Samsung",
                Description = "Samsung product",
                Category = new List<string>{"SmartPhone"},
                Price = 12000.00M,
                ImageFile = "samsung.jpg"
            },
            new Product()
            {
                Id = Guid.NewGuid(),
                Name = "Nokia",
                Description = "Nokia product",
                Category = new List<string>{"SmartPhone"},
                Price = 8000.00M,
                ImageFile = "nokia.jpg"
            },
        };
    }
}
