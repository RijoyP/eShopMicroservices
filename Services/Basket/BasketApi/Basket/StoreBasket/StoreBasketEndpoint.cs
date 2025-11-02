using BasketApi.Models;
using Carter;
using Mapster;
using MediatR;

namespace BasketApi.Basket.StoreBasket
{
    public record StoreBasketRequest(ShoppingCart Cart);
    public record StoreBasketResponse(string UserName);
    public class StoreBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            string guid = Guid.NewGuid().ToString();
            app.MapPost("/basket", async (StoreBasketRequest request, ISender sender) =>
            {
                var command = request.Adapt<StoreBasketCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<StoreBasketResponse>();
                return Results.Created($"/basket/{response.UserName}", response);

            })
            //.RequireAuthorization("CanWriteOrders")
            .WithDisplayName("CreateBasket")
            .WithSummary("Create Basket");
        }
    }
}