using BuildingBlocks.Exceptions;

namespace BasketApi.Excpetions
{
    public class BasketNotFoundException : NotFoundException
    {
        public BasketNotFoundException(string userName) : base("Basket", userName)
        {
        }
    }
}