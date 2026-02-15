using Microsoft.EntityFrameworkCore.Storage;
using POS.Shared.Abstractions;

namespace POS.Shared.Infrastructure;

/// <summary>
/// Wraps EF Core's IDbContextTransaction to implement <see cref="IUnitOfWorkTransaction"/>.
/// </summary>
public sealed class UnitOfWorkTransaction : IUnitOfWorkTransaction
{
    private readonly IDbContextTransaction _transaction;
    private bool _disposed;

    public UnitOfWorkTransaction(IDbContextTransaction transaction)
    {
        _transaction = transaction;
    }

    /// <inheritdoc />
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await _transaction.CommitAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        await _transaction.RollbackAsync(cancellationToken);
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        if (_disposed) return ValueTask.CompletedTask;
        _disposed = true;
        if (_transaction is IAsyncDisposable asyncDisposable)
            return asyncDisposable.DisposeAsync();
        _transaction.Dispose();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
