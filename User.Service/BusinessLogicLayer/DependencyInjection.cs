using Microsoft.Extensions.DependencyInjection;
using BusinessLogicLayer.Services.Abstractions;
using BusinessLogicLayer.Services.Implementions;

namespace BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<IEmailSenderService, EmailSenderEmail>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}