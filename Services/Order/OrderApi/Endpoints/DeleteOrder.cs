using Mapster;
using MediatR;
using Order.Application.Dtos;
using Order.Application.Orders.Commands.DeleteOrder;

namespace OrderApi.Endpoints
{
    public record DeleteOrderRequest(Guid Id);
    public record DeleteOrderResponse(bool isSuccess);

    public class DeleteOrder
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/orders/{id}", async (Guid Id, ISender sender) =>
            {
                var result = await sender.Send(new DeleteOrderCommand(Id));
                var response = result.Adapt<DeleteOrderResponse>();
                return Results.Ok(response);
            })
            .WithName("DeleteOrder")
            .WithSummary("Delete Order")
            .WithDescription("Delete Order");
        }
    }
    
}
