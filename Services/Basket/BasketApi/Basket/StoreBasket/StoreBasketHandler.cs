using BasketApi.Data;
using BasketApi.Models;
using BuildingBlocks.CQRS;
using DiscountApi.Protos;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BasketApi.Basket.StoreBasket
{
    public record StoreBasketCommand(ShoppingCart Cart) : ICommand<StoreBasketResult>;
    public record StoreBasketResult(string UserName);

    public class StoreBasketCommandValidator : AbstractValidator<StoreBasketCommand>
    {
        public StoreBasketCommandValidator()
        {
            RuleFor(x => x.Cart).NotNull().WithMessage("Cart Cannot be null");
            RuleFor(x => x.Cart.UserName).NotEmpty().WithMessage("Username is required");
        }
    }
    public class StoreBasketHandler(IBasketRepository repository, DiscountProtoService.DiscountProtoServiceClient discountProto, ILogger<StoreBasketHandler> logger) : ICommandHandler<StoreBasketCommand, StoreBasketResult>
    {
        public async Task<StoreBasketResult> Handle(StoreBasketCommand request, CancellationToken cancellationToken)
        {
            foreach (var item in request.Cart.Items)
            {
                var coupon = await discountProto.GetDiscountAsync(new GetDiscountRequest() { ProductName = item.ProductName });
                logger.LogInformation("StoreBasketHandler" + coupon.ProductName);
                item.Price -= coupon.Amount;
            }
            logger.LogInformation("StoreBasketHandler started");
            await repository.StoreBasket(request.Cart, cancellationToken);
            logger.LogInformation("StoreBasketHandler ended" + request.Cart.UserName);
            return new StoreBasketResult(request.Cart.UserName);
        }
    }
}