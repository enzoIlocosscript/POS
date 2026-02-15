namespace POS.Shared.Abstractions;

/// <summary>
/// Represents a database transaction started from <see cref="IUnitOfWork.BeginTransactionAsync"/>.
/// Commit or rollback, then dispose. Prefer using "await using" so Rollback is not required on exception.
/// </summary>
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    /// <summary>
    /// Commits the transaction. Call after SaveChangesAsync on the unit of work.
    /// </summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back the transaction. Call on failure or skip and dispose to roll back.
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
