using Microsoft.EntityFrameworkCore;
using POS.Shared.Abstractions;

namespace POS.Shared.Infrastructure;

/// <summary>
/// Base repository: all add/update/delete are tracked on the shared DbContext; nothing is persisted until
/// <see cref="IUnitOfWork.SaveChangesAsync"/> is called. Use the same TContext as
/// <see cref="UnitOfWork{TContext}"/> and register both with the same Scoped DbContext so they share one instance per request.
/// See README.RepositoryAndUnitOfWork.md for usage with Unit of Work.
/// </summary>
public abstract class BaseRepository<TContext, TEntity> : IRepository<TEntity>
    where TContext : DbContext
    where TEntity : class
{
    protected readonly TContext Context;
    protected readonly DbSet<TEntity> Set;

    protected BaseRepository(TContext context)
    {
        Context = context;
        Set = context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Set.FindAsync(new object[] { id }, cancellationToken);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().ToListAsync(cancellationToken);

    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
        return entity;
    }

    public virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Set.Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Set.Remove(entity);
        return Task.CompletedTask;
    }
}
