using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using InnoShop.User.Service.DataAccessLayer;

namespace User.Service.DataAccessLayer;

public static class DataAccessLayerDependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        return services;
    }
}