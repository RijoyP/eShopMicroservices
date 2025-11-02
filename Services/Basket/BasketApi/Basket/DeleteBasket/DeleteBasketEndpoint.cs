using BasketApi.Basket.GetBasket;
using Carter;
using Mapster;
using MediatR;

namespace BasketApi.Basket.DeleteBasket
{
    public record DeleteBasketResponse(string UserName);
    public class DeleteBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/basket{username}", async (string userName, ISender sender) =>
            {
                var result = await sender.Send(new DeleteBasketCommand(userName));
                var response = result.Adapt<DeleteBasketResponse>();
                Results.Ok(response);
            })
            .WithDisplayName("Delete Basket")
            .Produces<GetBasketResponse>(StatusCodes.Status200OK)
            .WithSummary("Delete Products");
        }
    }
}