using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using User.Service.DataAccessLayer.Repositories;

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