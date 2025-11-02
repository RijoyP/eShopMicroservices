using BasketApi.Dtos;
using Carter;
using Mapster;
using MediatR;

namespace BasketApi.Basket.CheckoutBasket
{
    public record CheckoutBasketRequest(BasketCheckoutDto BasketCheckoutDto);

    public record CheckoutBasketResponse(bool isSuccess);

    public class CheckoutBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/basket/checkout", async (CheckoutBasketRequest request, ISender sender) =>
            {
                var command = request.Adapt<CheckoutBasketCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<CheckoutBasketResponse>();
                return Results.Created($"/basket/{response.isSuccess}", response);

            })
            .WithDisplayName("BasketCheckout")
            .WithSummary("Basket Checkout");
        }
    }
}