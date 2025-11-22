using Microsoft.Extensions.DependencyInjection;
using Product.Service.PresentationLayer.MappingProfiles;

namespace Product.Service.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));
        return services;
    }
}