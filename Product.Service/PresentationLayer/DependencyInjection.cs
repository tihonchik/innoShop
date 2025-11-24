using System.Text;
using BusinessLogicLayer.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using PresentationLayer.MappingProfiles;
using PresentationLayer.MiddleWares;

namespace BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentationLayer(this IServiceCollection services, IConfiguration _configuration)
    {
        services.AddAutoMapper(typeof(MappingProfile));

        services.Configure<JwtOptions>(_configuration.GetSection(JwtOptions.SectionName));
        JwtOptions jwtOptions = _configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new ArgumentNullException();


        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,

                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                };
            });
        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder().RequireRole(Roles.Admin).Build();
        });

        return services;
    }

    public static WebApplication AddPresentationLayer(this WebApplication app)
    {
        app.UseMiddleware<ExeptionHandllingMiddleWare>();
        return app;
    }
}