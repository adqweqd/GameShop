using EasyCaching.Core.Configurations;
using GameShop.Dal.Common.Implementations;
using GameShop.Dal.Common.Interfaces;
using GameShop.Options.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameShop.Dal.Common.Extensions;


/// <summary>
///     Расширения для настройки Redis, InMemory и гибридным кэшем.
/// </summary>
public static class CacheExtensions
{
    /// <summary>
    ///     Регистрирует EasyCaching с поддержкой Redis, InMemory и гибридного провайдера.
    ///     Также настраивает сериализацию и компрессию, а также Pub/Sub канал синхронизации.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <param name="configuration">Конфигурация приложения (для получения настроек Redis).</param>
    /// <returns>Обновлённая коллекция сервисов.</returns>
    public static IServiceCollection AddEasyCachingCommon(this IServiceCollection services, IConfiguration configuration)
    {
        var redisOptionsSection = configuration.GetSection(nameof(RedisOptions));

        services.Configure<RedisOptions>(redisOptionsSection);
        var redisOptions = redisOptionsSection.Get<RedisOptions>();

        services.AddLZ4Compressor();

        services.AddEasyCaching(options =>
        {
            options.UseRedis(
                config =>
                {
                    config.DBConfig.Endpoints.Add(new ServerEndPoint(redisOptions!.Host, redisOptions.Port!.Value));
                    config.DBConfig.Password = redisOptions.Password;
                    config.DBConfig.Database = redisOptions.Database!.Value;
                    config.DBConfig.ConnectionTimeout = redisOptions.ConnectTimeout;
                    config.DBConfig.SyncTimeout = redisOptions.SyncTimeout;
                    config.DBConfig.AllowAdmin = true;
                    config.DBConfig.AbortOnConnectFail = false;

                    config.SerializerName = "msgpack";
                },
                "redis")
                   .WithMessagePack()
                   .WithCompressor();
            
        });

        services.AddScoped<ICacheProvider, EasyCacheProvider>();

        return services;
    }
}