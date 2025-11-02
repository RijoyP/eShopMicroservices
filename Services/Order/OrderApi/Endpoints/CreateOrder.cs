using Carter;
using Mapster;
using MediatR;
using Order.Application.Dtos;
using Order.Application.Orders.Commands.CreateOrder;

namespace OrderApi.Endpoints
{
    public record CreateOrderRequest(OrderDto Order);
    public record CreateOrderResponse(Guid Id);
    public class CreateOrder : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/orders", async (CreateOrderRequest request, ISender sender) =>
            {
                var command = request.Adapt<CreateOrderCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<CreateOrderResponse>();
                return Results.Created($"orders/id{response.Id}", response);
            })
            .WithName("CreateOrder")
            .WithSummary("Create Order")
            .WithDescription("Create Order");
        }
    }
}
