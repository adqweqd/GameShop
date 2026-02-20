using AspNet.Security.OpenId.Steam;
using GameShop.Options.Common;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameShop.WebApi.Common.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddSteamAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var authOptions = configuration.GetSection(nameof(AuthOptions)).Get<AuthOptions>();

        services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = SteamAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                //options.Cookie.Name = "steam_auth_test"; 
                //options.Cookie.HttpOnly = true;
                //options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; 
                //options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.Name = "__Host-auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;

                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;

                options.LoginPath = "/auth/steam";
                options.LogoutPath = "/auth/logout";
            })
            .AddSteam(options => 
            {
                options.ApplicationKey = authOptions.SteamApiKey; 
            });

        services.AddAuthorization(); 

        return services;
    }
}