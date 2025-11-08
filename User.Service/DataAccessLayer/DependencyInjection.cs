using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using InnoShop.User.Service.DataAccessLayer;
using User.Service.DataAccessLayer.Repositories;
using InnoShop.User.Service.DataAccessLayer.Repositories;

namespace User.Service.DataAccessLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}