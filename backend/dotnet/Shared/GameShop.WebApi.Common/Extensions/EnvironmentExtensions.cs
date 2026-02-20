using Microsoft.AspNetCore.Hosting;

namespace GameShop.WebApi.Common.Extensions;

public static class EnvironmentExtensions
{
    /// <summary>
    ///     Проверяет, запущено ли приложение в окружении с именем "Compose".
    ///     Используется, например, при запуске приложения внутри Docker Compose.
    /// </summary>
    /// <param name="environment">Объект окружения хоста.</param>
    /// <returns><c>true</c>, если текущее окружение называется "Compose"; иначе <c>false</c>.</returns>
    public static bool IsCompose(this IWebHostEnvironment environment)
    {
        return environment.EnvironmentName.Equals("Compose");
    }
}