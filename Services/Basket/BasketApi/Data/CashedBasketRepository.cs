using BasketApi.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace BasketApi.Data
{
    public class CashedBasketRepository(IBasketRepository repository, IDistributedCache distributedCache) : IBasketRepository
    {
        public async Task<ShoppingCart> GetBasket(string UserName, CancellationToken cancellationToken = default)
        {
            var cashedBasket = await distributedCache.GetStringAsync(UserName, cancellationToken);
            if (cashedBasket != null)
            {
                return JsonSerializer.Deserialize<ShoppingCart>(cashedBasket)!;
            }
            var basket = await repository.GetBasket(UserName, cancellationToken);
            await distributedCache.SetStringAsync(UserName, JsonSerializer.Serialize(basket), cancellationToken);
            return basket;
        }

        public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
        {
            await repository.StoreBasket(basket, cancellationToken);
            await distributedCache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(basket), cancellationToken);
            return basket;
        }

        public async Task<bool> DeleteBasket(string UserName, CancellationToken cancellationToken = default)
        {
            await repository.DeleteBasket(UserName, cancellationToken);
            await distributedCache.RemoveAsync(UserName, cancellationToken);
            return true;
        }
    }
}