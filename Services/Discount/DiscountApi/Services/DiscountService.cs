using DiscountApi.Data;
using DiscountApi.Models;
using DiscountApi.Protos;
using Grpc.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace DiscountApi.Services
{
    public class DiscountService(DiscountContext discountContext, ILogger<DiscountService> logger) : DiscountProtoService.DiscountProtoServiceBase
    {
        public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            var discount = await discountContext.Coupones.FirstOrDefaultAsync(x => x.ProductName == request.ProductName);
            if (discount == null)
            {
                discount = new Coupon { Id = 0, ProductName = "No Discount", Amount = 0, Description = "No Discount" };
            }

            logger.LogInformation("DiscountService started" + discount?.ProductName);
            var couponModel = discount.Adapt<CouponModel>();
            logger.LogInformation("DiscountService ended" + couponModel.ProductName);
            return couponModel;
        }

        public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
        {
            var coupon = request.Coupon.Adapt<Coupon>();
            if (coupon == null)
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, ""));
            }
            discountContext.Coupones.Add(coupon);
            await discountContext.SaveChangesAsync();

            logger.LogInformation("loggin started");
            var couponModel = coupon.Adapt<CouponModel>();
            return couponModel;
        }

        public override Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
        {
            return base.UpdateDiscount(request, context);
        }

        public override Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
        {
            return base.DeleteDiscount(request, context);
        }
    }
}
