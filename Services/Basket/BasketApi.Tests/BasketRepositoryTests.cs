using BasketApi.Data;
using BasketApi.Excpetions;
using BasketApi.Models;
using Marten;
using Marten.Linq;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketApi.Tests
{
    public class BasketRepositoryTests
    {
        [Fact]
        public async Task GetBasket_ThrowsBasketNotFoundException_WhenBasketNotFound()
        {
            // Arrange
            var userName = "nonexistent";
            var sessionMock = new Mock<IDocumentSession>();
            sessionMock.Setup(s => s.LoadAsync<ShoppingCart>(userName, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ShoppingCart)null);

            var repo = new BasketRepository(sessionMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<BasketNotFoundException>(() => repo.GetBasket(userName));
        }


        [Fact]
        public async Task GetBasket_ReturnsBasket_WhenBasketExists()
        {
            // Arrange
            var userName = "existinguser";
            var expectedCart = new ShoppingCart { UserName = userName, Items = new List<ShoppingCartItem>() };
            var sessionMock = new Mock<IDocumentSession>();
            sessionMock.Setup(s => s.LoadAsync<ShoppingCart>(userName, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedCart);

            var repo = new BasketRepository(sessionMock.Object);

            // Act
            var result = await repo.GetBasket(userName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userName, result.UserName);
            Assert.Empty(result.Items);
        }
    }
}
