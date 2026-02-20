using Centrifugo.AspNetCore.Configuration;
using Centrifugo.AspNetCore.Extensions;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.Centrifugo.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameShop.Messages.Common;

public static class ConfigureServices
{
    public static IServiceCollection AddCentrifugoMessageService(this IServiceCollection services, IConfiguration configuration)
    {
        var centrifugoOptions =
            configuration.GetSection(nameof(CentrifugoOptions))
                .Get<CentrifugoOptions>();

        services.AddCentrifugoClient(centrifugoOptions);

        services.AddScoped<IMessageService, CentrifugoMessageService>();

        return services;
    }
}