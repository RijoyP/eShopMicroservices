using Carter;
using Mapster;
using MediatR;
using Order.Application.Dtos;
using Order.Application.Orders.Commands.UpdateOrder;

namespace OrderApi.Endpoints
{
    public record UpdateOrderRequest(OrderDto Order);
    public record UpdateOrderResponse(Guid Id);

    public class UpdateOrder
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/orders", async (UpdateOrderRequest request, ISender sender) =>
            {
                var command = request.Adapt<UpdateOrderCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<UpdateOrderResponse>();
                return Results.Ok(response);
            })
            .WithName("UpdateOrder")
            .WithSummary("Update Order")
            .WithDescription("Update Order");
        }
    }
}
