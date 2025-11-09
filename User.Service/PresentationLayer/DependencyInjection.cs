using User.Service.PresentationLayer.MiddleWares;

namespace User.Service.PresentationLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));
        return services;
    }

    public static WebApplication AddPresentationLayer(this WebApplication app)
    {

        app.UseMiddleware<ExeptionHandllingMiddleWare>();

        return app;
    }
}