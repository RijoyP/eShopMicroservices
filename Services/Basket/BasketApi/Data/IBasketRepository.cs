using BasketApi.Models;

namespace BasketApi.Data
{
    public interface IBasketRepository
    {
        public Task<ShoppingCart> StoreBasket(ShoppingCart Cart, CancellationToken cancellationToken = default);
        public Task<ShoppingCart> GetBasket(string UserName, CancellationToken cancellationToken = default);
        public Task<bool> DeleteBasket(string UserName, CancellationToken cancellationToken = default);
    }
}