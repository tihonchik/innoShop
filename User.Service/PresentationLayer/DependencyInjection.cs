using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using User.Service.BusinessLogicLayer.Services;
using User.Service.DataAccessLayer;
using User.Service.DataAccessLayer.Entities;
using User.Service.PresentationLayer.MiddleWares;

namespace User.Service.PresentationLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidAudience = JwtService.AUDIENCE,

                ValidateIssuer = true,
                ValidIssuer = JwtService.ISSUER,

                ValidateLifetime = true,

                IssuerSigningKey = JwtService.GenerateSymmetricSecurityKey(),
                ValidateIssuerSigningKey = true
            };
        });
        services.AddAuthorization();

        // services.AddIdentityApiEndpoints<UserEntity>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
        // services.AddIdentity<UserEntity, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
        services.AddIdentityCore<UserEntity>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddUserManager<UserManager<UserEntity>>().AddDefaultTokenProviders();


        return services;
    }

    public static WebApplication AddPresentationLayer(this WebApplication app)
    {

        // app.UseMiddleware<ExeptionHandllingMiddleWare>();

        // app.MapIdentityApi<UserEntity>();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}