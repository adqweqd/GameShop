using System.ComponentModel.DataAnnotations;

namespace GameShop.Options.Common;

public class DbOptions
{
    /// <summary>
    ///     Строка подключения к базе данных.
    /// </summary>
    [Required]
    public string? ConnectionString { get; init; }
}