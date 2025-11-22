using Microsoft.Extensions.DependencyInjection;
using Product.Service.BusinessLogicLayer.Services;

namespace Product.Service.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}