using BuildingBlocks.Exceptions;

namespace CatelogApi.Exceptions
{
    public class ProductNotFound: NotFoundException
    {
        public ProductNotFound(Guid Id) : base("Product", Id)
        {

        }
    }
}
