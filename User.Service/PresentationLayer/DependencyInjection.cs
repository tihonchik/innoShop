using System.Text;
using BusinessLogicLayer.Options;
using BusinessLogicLayer.Services.Abstractions;
using BusinessLogicLayer.Services.Implementions;
using DataAccessLayer.AppDbContext;
using DataAccessLayer.Entities;
using Greet;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using PresentationLayer.MappingProfiles;
using PresentationLayer.MiddleWares;

namespace PresentationLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services, IConfiguration _configuration)
    {
        services.AddAutoMapper(typeof(MappingProfile));

        services.AddGrpcClient<Greeter.GreeterClient>(options =>
        {
            options.Address = new Uri(_configuration["GrpcUrl"] ?? throw new ArgumentNullException());
        });

        services.Configure<JwtOptions>(_configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IJwtService, JwtService>();
        JwtOptions jwtOptions = _configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new ArgumentNullException();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidAudience = jwtOptions.Audience,

                ValidateIssuer = true,
                ValidIssuer = jwtOptions.Issuer,

                ValidateLifetime = true,

                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                ValidateIssuerSigningKey = true
            };
        });
        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder().RequireRole(Roles.Admin).Build();
        });

        services.AddIdentityCore<UserEntity>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddUserManager<UserManager<UserEntity>>().AddDefaultTokenProviders();


        return services;
    }

    public static WebApplication AddPresentationLayer(this WebApplication app)
    {

        app.UseMiddleware<ExeptionHandllingMiddleWare>();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}