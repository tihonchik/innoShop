using BusinessLogicLayer.Services.Abstractions;
using Greet;
using Grpc.Core;

namespace PresentationLayer.Protos;

public class GreeterService(IProductService _productService) : Greeter.GreeterBase
{
    public override async Task<BoolReply> SoftDeleteProductsByUserId(UserIdRequest request, ServerCallContext context)
    {
        try
        {
            await _productService.SoftDeleteAllProductsAsync(request.UserId);
            return new BoolReply { Successed = true };
        }
        catch (Exception)
        {
            return new BoolReply { Successed = false };
        }
    }

    public override async Task<BoolReply> RestoreProductsByUserId(UserIdRequest request, ServerCallContext context)
    {
        try
        {
            await _productService.RestoreAllProductsAsync(request.UserId);
            return new BoolReply { Successed = true };
        }
        catch (Exception)
        {
            return new BoolReply { Successed = false };
        }
    }
}