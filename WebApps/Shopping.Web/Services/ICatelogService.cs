using Shopping.Web.Models.Catelog;

namespace Shopping.Web.Services
{
    public interface ICatelogService
    {
        Task<GetProductResponse> GetProducts(int pageNumber = 1, int pageSize = 10);

        Task<GetProductByIdResponse> GetProduct(Guid id);

    }
}
