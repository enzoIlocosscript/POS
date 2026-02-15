using Microsoft.EntityFrameworkCore;
using POS.Shared.Abstractions;

namespace POS.Shared.Infrastructure;

/// <summary>
/// Base unit of work implementation that wraps an EF Core DbContext.
/// Register as Scoped in each module with the same DbContext used by
/// <see cref="BaseRepository{TContext,TEntity}"/> so repository and unit of work share one context per request.
/// Use repositories for read/add/update/delete (tracked in memory); call SaveChangesAsync here to persist.
/// See README.RepositoryAndUnitOfWork.md for registration and usage with repositories.
/// </summary>
public class UnitOfWork<TContext> : IUnitOfWork
    where TContext : DbContext
{
    private readonly TContext _context;
    private bool _disposed;

    public UnitOfWork(TContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public virtual async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public virtual async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        return new UnitOfWorkTransaction(transaction);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (disposing)
            _context.Dispose();
        _disposed = true;
    }
}
