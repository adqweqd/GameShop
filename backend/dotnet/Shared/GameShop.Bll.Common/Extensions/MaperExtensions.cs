using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace GameShop.Bll.Common.Extensions;

public static class MaperExtensions
{
    public static IServiceCollection AddMapsterCommon(this IServiceCollection services)
    {
        services.AddMapster();

        return services;
    }
}