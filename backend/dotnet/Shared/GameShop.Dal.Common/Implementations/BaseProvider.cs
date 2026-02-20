using GameShop.Contracts.Common.Interfaces;
using GameShop.Dal.Common.Interfaces;
using GameShop.Dal.Common.ValueObjects;
using GameShop.WebApi.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Dal.Common.Implementations;

public abstract class BaseProvider<TEntity, TKey, TDbContext> : IBaseProvider<TEntity, TKey, TDbContext>
    where TEntity : class, IEntity<TKey>
    where TKey : IEquatable<TKey>
    where TDbContext : IBaseDbContext
{
    public DbSet<TEntity> Set { get; }
    public TDbContext DbContext { get; }

    protected BaseProvider(TDbContext dbContext)
    {
        DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        Set = dbContext.Set<TEntity>() ?? throw new ArgumentNullException(nameof(DbSet<TEntity>));
    }

    public virtual async Task<TEntity?> GetAsync(TKey key, EntityTrackingType trackingType)
    {
        var query = Set.Where(e => e.Id.Equals(key));
        if (trackingType is EntityTrackingType.NoTracking)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync();
    }

    public virtual async Task<TEntity> CreateAsync(TEntity entity)
    {
        var entry = await Set.AddAsync(entity);
        await DbContext.SaveChangesAsync();

        var result = await GetAsync(entry.Entity.Id, EntityTrackingType.NoTracking);
        return result!;
    }

    public virtual async Task<IList<TEntity>> SetAsync(IList<TEntity> entities)
    {
        await Set.BulkInsertAsync(entities, options => { options.AutoMapOutputDirection = true; });
        return entities;
    }

    public virtual async Task<TEntity> UpdateAsync(TEntity entity)
    {
        var originalEntity = await Set.FirstOrDefaultAsync(e => e.Id.Equals(entity.Id));
        if (originalEntity is null)
        {
              throw new EntityNotFoundException();
        }

        Set.Entry(originalEntity).CurrentValues.SetValues(entity);
        await DbContext.SaveChangesAsync();

        return originalEntity;
    }

    public virtual async Task<IList<TEntity>> UpdateSetAsync(IList<TEntity> entities)
    {
        await Set.BulkUpdateAsync(entities);
        return entities;
    }


    public virtual async Task DeleteAsync(TKey key, string? reason = null)
    {
        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            await Set
                .Where(e => e.Id.Equals(key))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => ((ISoftDelete)p).IsDeleted, true)
                    .SetProperty(p => ((ISoftDelete)p).DeletedDt, DateTimeOffset.UtcNow)
                    .SetProperty(p => ((ISoftDelete)p).DeletedReason, reason));
        }
        else
        {
            await Set
                .Where(e => e.Id.Equals(key))
                .ExecuteDeleteAsync();
        }
    }

    public virtual async Task DeleteAsync(TEntity entity, string? reason = null)
    {
        await DeleteAsync(entity.Id, reason);
    }

    public virtual async Task DeleteAsync(IList<TKey> keys, string? reason = null)
    {
        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            await Set
                .Where(e => keys.Contains(e.Id))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => ((ISoftDelete)p).IsDeleted, true)
                    .SetProperty(p => ((ISoftDelete)p).DeletedDt, DateTimeOffset.UtcNow)
                    .SetProperty(p => ((ISoftDelete)p).DeletedReason, reason));
        }
        else
        {
            await Set
                .Where(e => keys.Contains(e.Id))
                .ExecuteDeleteAsync();
        }
    }

    public virtual async Task DeleteAsync(IList<TEntity> entities, string? reason = null)
    {
        var ids = entities.Select(e => e.Id).ToList();
        await DeleteAsync(ids, reason);
    }
    public virtual async Task HardDeleteAsync(TKey key)
    {
        await Set
            .IgnoreQueryFilters()
            .Where(e => e.Id.Equals(key))
            .ExecuteDeleteAsync();
    }

    public virtual async Task HardDeleteAsync(TEntity entity)
    {
        await HardDeleteAsync(entity.Id);
    }

    public virtual async Task HardDeleteAsync(IList<TKey> keys)
    {
        await Set
            .IgnoreQueryFilters()
            .Where(e => keys.Contains(e.Id))
            .ExecuteDeleteAsync();
    }

    public virtual async Task HardDeleteAsync(IList<TEntity> entities)
    {
        var ids = entities.Select(e => e.Id).ToList();
        await HardDeleteAsync(ids);
    }
    
    public virtual async Task RestoreAsync(TKey key)
    {
        if (!typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
            return;

        await Set
            .IgnoreQueryFilters() 
            .Where(e => e.Id.Equals(key))
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => ((ISoftDelete)p).IsDeleted, false)
                .SetProperty(p => ((ISoftDelete)p).DeletedDt, (DateTimeOffset?)null)
                .SetProperty(p => ((ISoftDelete)p).DeletedReason, (string?)null));
    }

    public virtual async Task RestoreAsync(TEntity entity)
    {
        await RestoreAsync(entity.Id);
    }

    public virtual async Task RestoreAsync(IList<TKey> keys)
    {
        if (!typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
            return;

        await Set
            .IgnoreQueryFilters()
            .Where(e => keys.Contains(e.Id))
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => ((ISoftDelete)p).IsDeleted, false)
                .SetProperty(p => ((ISoftDelete)p).DeletedDt, (DateTimeOffset?)null)
                .SetProperty(p => ((ISoftDelete)p).DeletedReason, (string?)null));
    }

    public virtual async Task RestoreAsync(IList<TEntity> entities)
    {
        var ids = entities.Select(e => e.Id).ToList();
        await RestoreAsync(ids);
    }
}