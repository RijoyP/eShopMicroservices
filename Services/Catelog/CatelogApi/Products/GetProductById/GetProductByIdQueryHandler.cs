using BuildingBlocks.CQRS;
using CatelogApi.Exceptions;
using CatelogApi.Models;
using Marten;

namespace CatelogApi.Products.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResult>;

    public record GetProductByIdResult(Product Product);
    public class GetProductByIdQueryHandler(IDocumentSession session, ILogger<GetProductByIdQueryHandler> logger ) : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductByIdQueryHandler Invoked");
            var product = await session.LoadAsync<Product>(request.Id, cancellationToken);
            if(product is null)
            {
                throw new ProductNotFound(request.Id);
            }
            return new GetProductByIdResult(product);
        }
    }
}
