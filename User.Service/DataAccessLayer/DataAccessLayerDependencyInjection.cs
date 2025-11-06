using Microsoft.Extensions.DependencyInjection;
using InnoShop.User.Service.DataAccessLayer;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.User.Service.DataAccessLayer;

public static class DataAccessLayerDependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        return services;
    }
}