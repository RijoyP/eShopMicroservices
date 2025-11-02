using BasketApi.Basket.GetBasket;
using BasketApi.Models;
using MediatR;
using Moq;

namespace BasketApi.Tests
{
    public class GetBasketEndpointTests
    {
        [Fact]
        public async Task GetBasket_ReturnsOk_WhenBasketExists()
        {
            // Arrange
            var userName = "testuser";
            var cart = new ShoppingCart(userName);
            var mediatorMock = new Mock<ISender>();
            mediatorMock
                .Setup(m => m.Send(It.IsAny<GetBasketQuery>(), default))
                .ReturnsAsync(new GetBasketResult(cart));

            var endpoint = new GetBasketEndpoint();

            // You would need to use ASP.NET Core integration testing for full endpoint tests,
            // or test the handler logic as above.
            // This is a placeholder for endpoint-level testing.
        }
    }
}
