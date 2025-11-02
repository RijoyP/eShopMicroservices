using BuildingBlocks.Pagination;
using Mapster;
using MediatR;
using Order.Application.Dtos;
using Order.Application.Orders.Queries.GetOrders;

namespace OrderApi.Endpoints
{
    public record GetOrdersRequest(PaginationRequest PaginationRequest);
    public record GetOrdersResponse(IEnumerable<OrderDto> Orders);

    public class GetOrders
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/orders/customer/{customerId}", async ([AsParameters] PaginationRequest PaginationRequest, ISender sender) =>
            {
                var result = await sender.Send(new GetOrdersQuery(PaginationRequest));
                var response = result.Adapt<GetOrdersResponse>();
                return Results.Ok(response);
            })
            .WithName("GetOrders")
            .WithSummary("Get Orders")
            .WithDescription("Get Orders");
        }
    }
    
}
