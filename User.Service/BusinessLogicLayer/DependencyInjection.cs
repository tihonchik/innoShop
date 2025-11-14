using Microsoft.Extensions.DependencyInjection;
using User.Service.BusinessLogicLayer.Models;
using User.Service.BusinessLogicLayer.Services;

namespace User.Service.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEmailSenderService, EmailSenderEmail>();
        services.AddAutoMapper(typeof(MappingProfile));

        return services;
    }
}