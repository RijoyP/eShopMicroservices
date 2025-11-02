using BasketApi.Data;
using BasketApi.Models;
using BuildingBlocks.CQRS;

namespace BasketApi.Basket.GetBasket
{
    public record GetBasketQuery(string UserName) : IQuery<GetBasketResult>;
    public record GetBasketResult(ShoppingCart Cart);
    public class GetBasketQueryHandler(IBasketRepository repository) : IQueryHandler<GetBasketQuery, GetBasketResult>
    {
        public async Task<GetBasketResult> Handle(GetBasketQuery request, CancellationToken cancellationToken)
        {
            var result = await repository.GetBasket(request.UserName, cancellationToken);
            return new GetBasketResult(result);
        }
    }
}