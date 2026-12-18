using Grpc.Core;
using Mapster;
using Microstore.Service.DiscountGrpc.Models;

namespace Microstore.Service.DiscountGrpc.Services;

public partial class DiscountService
    (DiscountContext dbContext, ILogger<DiscountService> logger)
    : DiscountProtoService.DiscountProtoServiceBase
{
    [LoggerMessage
    (
        EventId = 1,
        Level = LogLevel.Information,
        Message = "Discount is retrieved for ProductName: {productName}, Amount: {amount}"
    )]
    private static partial void LogDiscountRetrieved
    (
        ILogger logger,
        string productName,
        int amount
    );

    [LoggerMessage
    (
        EventId = 2,
        Level = LogLevel.Information,
        Message = "Discount is successfully created. ProductName: {productName}"
    )]
    private static partial void LogDiscountCreated
    (
        ILogger logger,
        string productName
    );

    [LoggerMessage
    (
        EventId = 3,
        Level = LogLevel.Information,
        Message = "Discount is successfully updated. ProductName: {productName}"
    )]
    private static partial void LogDiscountUpdated
    (
        ILogger logger,
        string productName
    );

    [LoggerMessage
    (
        EventId = 4,
        Level = LogLevel.Information,
        Message = "Discount is successfully deleted. ProductName: {productName}"
    )]
    private static partial void LogDiscountDeleted
    (
        ILogger logger,
        string productName
    );

    public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        Coupon? coupon = await dbContext.Coupons
            .FirstOrDefaultAsync(c => c.ProductName == request.ProductName);
        if (coupon is null)
        {
            coupon = new Coupon { ProductName = "No Discount", Amount = 0, Description = "No Discount Desc" };
        }

        LogDiscountRetrieved(logger, coupon.ProductName, coupon.Amount);

        CouponModel couponModel = coupon.Adapt<CouponModel>();
        return couponModel;
    }

    public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        Coupon coupon = request.Coupon.Adapt<Coupon>();
        if (coupon is null)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid coupon"));
        }

        await dbContext.Coupons.AddAsync(coupon);
        await dbContext.SaveChangesAsync();

        LogDiscountCreated(logger, coupon.ProductName);
        CouponModel couponModel = coupon.Adapt<CouponModel>();
        return couponModel;
    }

    public override async Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        Coupon coupon = request.Coupon.Adapt<Coupon>();
        if (coupon is null)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid coupon"));
        }

        dbContext.Coupons.Update(coupon);
        await dbContext.SaveChangesAsync();

        LogDiscountUpdated(logger, coupon.ProductName);
        CouponModel couponModel = coupon.Adapt<CouponModel>();
        return couponModel;
    }

    public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        Coupon? coupon = await dbContext.Coupons
            .FirstOrDefaultAsync(c => c.ProductName == request.ProductName);
        if (coupon is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductName={request.ProductName} is not found"));
        }
        dbContext.Coupons.Remove(coupon);
        await dbContext.SaveChangesAsync();

        LogDiscountDeleted(logger, request.ProductName);
        return new DeleteDiscountResponse { Success = true };
    }

}
