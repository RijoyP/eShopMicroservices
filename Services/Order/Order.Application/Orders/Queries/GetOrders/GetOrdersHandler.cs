using BuildingBlocks.CQRS;
using BuildingBlocks.Pagination;
using Microsoft.EntityFrameworkCore;
using Order.Application.Data;
using Order.Application.Dtos;
using Order.Application.Extension;

namespace Order.Application.Orders.Queries.GetOrders
{
    public class GetOrdersHandler(IApplicationDbContext dbContext) : IQueryHandler<GetOrdersQuery, GetOrdersResult>
    {
        public async Task<GetOrdersResult> Handle(GetOrdersQuery query, CancellationToken cancellationToken)
        {
            var pageIndex = query.PaginationRequest.pageIndex;
            var pageSize = query.PaginationRequest.pageSize;

            var totalCount = await dbContext.Orders.LongCountAsync();

            var orders = await dbContext.Orders
                               .Include(o => o.OrderItems)
                               .OrderBy(o => o.OrderName.Value)
                               .Take(pageSize)
                               .Skip(pageIndex * pageSize)
                               .ToListAsync(cancellationToken);
            return new GetOrdersResult(
                new PaginatedResult<OrderDto>(
                    pageIndex,
                    pageSize,
                    totalCount,
                    orders.ToOrderDtoList()));
        }
    }
}
