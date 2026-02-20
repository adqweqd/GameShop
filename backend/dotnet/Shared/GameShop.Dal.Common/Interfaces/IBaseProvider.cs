using System.Linq.Expressions;
using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Dal.Common.Interfaces;

public interface IBaseProvider<TEntity, TKey, out TDbContext>
    where TEntity : class, IEntity<TKey>
    where TKey : IEquatable<TKey>
    where TDbContext : IBaseDbContext
{
    /// <summary>
    ///     Набор сущностей <see cref="DbSet{TEntity}" />, ассоциированных с текущим контекстом данных.
    ///     Используется для построения запросов и манипуляций с данными.
    /// </summary>
    DbSet<TEntity> Set { get; }

    /// <summary>
    ///     Экземпляр контекста базы данных, используемый текущим провайдером.
    ///     Предоставляет доступ к транзакциям, SQL-командам, ChangeTracker и т.д.
    /// </summary>
    TDbContext DbContext { get; }

    /// <summary>
    ///     Получает сущность по ключу с возможностью указания режима отслеживания изменений.
    /// </summary>
    /// <param name="key">Уникальный идентификатор сущности.</param>
    /// <param name="trackingType">Режим отслеживания: <c>Tracking</c> или <c>NoTracking</c>.</param>
    /// <returns>Найденная сущность или <c>null</c>, если не найдена.</returns>
    Task<TEntity?> GetAsync(TKey key, EntityTrackingType trackingType);

    /// <summary>
    ///     Создаёт новую сущность в базе данных.
    /// </summary>
    /// <param name="entity">Создаваемая сущность.</param>
    /// <returns>Созданная сущность с заполненными полями (например, идентификатором).</returns>
    Task<TEntity> CreateAsync(TEntity entity);

    /// <summary>
    ///     Создаёт несколько сущностей в базе данных.
    /// </summary>
    /// <param name="entities">Список сущностей для создания.</param>
    /// <returns>Список созданных сущностей.</returns>
    Task<IList<TEntity>> SetAsync(IList<TEntity> entities);

    /// <summary>
    ///     Обновляет существующую сущность в базе данных.
    /// </summary>
    /// <param name="entity">Обновляемая сущность.</param>
    /// <returns>Обновлённая сущность.</returns>
    Task<TEntity> UpdateAsync(TEntity entity);

    /// <summary>
    ///     Обновляет несколько сущностей в базе данных.
    /// </summary>
    /// <param name="entities">Список сущностей для обновления.</param>
    /// <returns>Список обновлённых сущностей.</returns>
    Task<IList<TEntity>> UpdateSetAsync(IList<TEntity> entities);

    /// <summary>
    /// Удаляет сущность. Если сущность реализует ISoftDelete — помечает как удаленную.
    /// </summary>
    Task DeleteAsync(TKey key, string? reason = null);

    /// <summary>
    /// Удаляет сущность. Если сущность реализует ISoftDelete — помечает как удаленную.
    /// </summary>
    Task DeleteAsync(TEntity entity, string? reason = null);

    /// <summary>
    /// Удаляет список сущностей.
    /// </summary>
    Task DeleteAsync(IList<TKey> keys, string? reason = null);

    /// <summary>
    /// Удаляет список сущностей.
    /// </summary>
    Task DeleteAsync(IList<TEntity> entities, string? reason = null);
    
    Task HardDeleteAsync(TKey key);
    
    Task HardDeleteAsync(TEntity entity);
    
    Task HardDeleteAsync(IList<TKey> key);
    
    Task HardDeleteAsync(IList<TEntity> entities);

    // --- RESTORE (New) ---

    /// <summary>
    /// Восстанавливает ранее удаленную сущность (только для ISoftDelete).
    /// </summary>
    Task RestoreAsync(TKey key);

    /// <summary>
    /// Восстанавливает ранее удаленную сущность (только для ISoftDelete).
    /// </summary>
    Task RestoreAsync(TEntity entity);

    /// <summary>
    /// Восстанавливает список сущностей по ключам.
    /// </summary>
    Task RestoreAsync(IList<TKey> keys);

    /// <summary>
    /// Восстанавливает список сущностей.
    /// </summary>
    Task RestoreAsync(IList<TEntity> entities);
}
   