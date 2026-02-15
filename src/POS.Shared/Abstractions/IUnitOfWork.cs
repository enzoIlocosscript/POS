namespace POS.Shared.Abstractions;

/// <summary>
/// Unit of work contract: persist changes and optionally run inside a transaction.
/// Implementations typically wrap a DbContext. Use the base <see cref="Infrastructure.UnitOfWork{TContext}"/> in each module.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Persists all changes tracked by the underlying context (single transaction if no explicit transaction was started).
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts a new database transaction. Call SaveChangesAsync then CommitAsync on the returned transaction,
    /// or dispose without committing to roll back. Prefer "await using var transaction = await uow.BeginTransactionAsync();"
    /// </summary>
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
