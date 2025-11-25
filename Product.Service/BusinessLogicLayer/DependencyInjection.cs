using BusinessLogicLayer.Services.Abstractions;
using BusinessLogicLayer.Services.Implementions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using PresentationLayer.Protos;

namespace BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        services.AddGrpc();

        return services;
    }

    public static WebApplication AddBusinessLogicLayer(this WebApplication app)
    {
        app.MapGrpcService<GreeterService>();
        return app;
    }
}