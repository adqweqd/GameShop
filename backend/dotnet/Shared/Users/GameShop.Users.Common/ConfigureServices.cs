using GameShop.Dal.Common.Extensions;
using GameShop.Users.Bll.Implementations;
using GameShop.Users.Bll.Interfaces;
using GameShop.Users.Common.Middlewares;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.Users.Dal.Implementations;
using GameShop.Users.Dal.Interfaces;
using GameShop.Users.Dal.Persistence;
using GameShop.WebApi.Common.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameShop.Users.Common;

public static class ConfigureServices
{
    public static IServiceCollection AddUserContext(this IServiceCollection services, IConfiguration configuration)
    {
        
        services.AddSteamAuth(configuration);
        services.AddPostgresDbContext<IUserDbContext, UserDbContext>(configuration);
        
        services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

        
        services.AddScoped<IUserProvider, UserProvider>();
        services.AddScoped<IUserService, UserService>(); 
        services.AddScoped<IUserContext, UserContextAccessor>();
        
        
        return services;
    }

    public static IApplicationBuilder UseUserContext(this IApplicationBuilder app)
    {
        app.UseMiddleware<UserContextMiddleware>();
        return app;
    }
}