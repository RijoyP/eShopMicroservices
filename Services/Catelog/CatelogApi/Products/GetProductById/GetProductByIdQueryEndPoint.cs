using Carter;
using CatelogApi.Models;
using CatelogApi.Products.GetProducts;
using Mapster;
using MediatR;

namespace CatelogApi.Products.GetProductById
{
    public record GetProductByIdResponse(Product product);
    public class GetProductByIdQueryEndPoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products{id}", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new GetProductByIdQuery(id));
                var response = result.Adapt<GetProductByIdResponse>();
                return Results.Ok(response);
            })
            .WithDisplayName("GetProductsById")
            .Produces<GetProductByIdResponse>(StatusCodes.Status200OK)
            .WithSummary("Get Products By Id");
        }
    }
}
