using EasyCaching.Core;
using GameShop.Dal.Common.Interfaces;

namespace GameShop.Dal.Common.Implementations;

public class EasyCacheProvider : ICacheProvider
{
    private readonly IEasyCachingProvider _provider;

    /// <summary>
    ///     Создаёт новый экземпляр <see cref="EasyCacheProvider" /> с использованием фабрики кэш-провайдеров.
    /// </summary>
    /// <param name="factory">Фабрика для получения провайдера кэша.</param>
    public EasyCacheProvider(IEasyCachingProviderFactory factory)
    {
        _provider = factory.GetCachingProvider("redis");
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var result = await _provider.GetAsync<T>(key);
        return result.HasValue ? result.Value : default;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiration)
    {
        await _provider.SetAsync(key, value, expiration);
    }

    public async Task RemoveAsync(string key)
    {
        await _provider.RemoveAsync(key);
    }

    public async Task RemoveAsync(List<string> keys)
    {
        await _provider.RemoveAllAsync(keys);
    }

    public async Task RemoveByPrefixAsync(string prefix)
    {
        await _provider.RemoveByPrefixAsync(prefix);
    }

    public async Task RemoveByPrefixAsync(List<string> prefixes)
    {
        foreach (var prefix in prefixes)
        {
            await _provider.RemoveByPrefixAsync(prefix);
        }
    }
}