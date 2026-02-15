# Repository and Unit of Work Usage

Repository and Unit of Work **share the same `DbContext`** in a request. The repository tracks changes in memory; the unit of work commits them (and can wrap them in a transaction).

## Where to register: **Infrastructure** only (not Application)

Add DbContext, Unit of Work, and repositories in **each module’s Infrastructure** `DependencyInjection.cs`, inside the existing `AddXxxInfrastructure(IServiceCollection services)` method.

- **Application** = MediatR, MassTransit, interfaces (no EF or concrete persistence).
- **Infrastructure** = DbContext, `UnitOfWork<TContext>`, repository implementations (concrete persistence).

Example file: `src/Modules/Identity/POS.Module.Identity.Infrastructure/DependencyInjection.cs`.

## Registration (per module, in Infrastructure DependencyInjection)

Register the **same** `DbContext` as **Scoped**. Then register the unit of work and repositories so they receive that context via constructor injection. One context instance per request is shared.

```csharp
// 1. DbContext (one per module)
services.AddDbContext<IdentityDbContext>(options => ...);

// 2. Unit of Work – wraps the same context, used to SaveChanges and run transactions
services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<IdentityDbContext>(sp.GetRequiredService<IdentityDbContext>()));

// 3. Repositories – use the same context (track entities; no persist until SaveChanges)
services.AddScoped<IUserRepository, UserRepository>();  // UserRepository ctor takes IdentityDbContext
```

`UserRepository` would look like:

```csharp
public class UserRepository : BaseRepository<IdentityDbContext, User>, IUserRepository
{
    public UserRepository(IdentityDbContext context) : base(context) { }
}
```

So: **DbContext**, **UnitOfWork&lt;IdentityDbContext&gt;** and **UserRepository** all get the **same** `IdentityDbContext` instance per scope (e.g. per HTTP request).

## Flow in a handler or service

1. Inject **`IRepository<T>`** (or your custom `IUserRepository`) and **`IUnitOfWork`**.
2. Use the repository to **read** and **add/update/delete** (changes are only tracked on the context).
3. Call **`IUnitOfWork.SaveChangesAsync()`** when you want to **persist** those changes.

### Simple (no explicit transaction)

```csharp
public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public CreateUserHandler(IUserRepository users, IUnitOfWork uow)
    {
        _users = users;
        _uow = uow;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User { ... };
        await _users.AddAsync(user, cancellationToken);   // tracked by context, not yet saved
        await _uow.SaveChangesAsync(cancellationToken);   // one round-trip, one transaction
        return Result<Guid>.Success(user.Id);
    }
}
```

### With an explicit transaction (multiple operations, one commit/rollback)

Use **`IUnitOfWork.BeginTransactionAsync()`** when you need a single transaction across several repository calls and one `SaveChangesAsync`.

```csharp
public async Task<Result<Guid>> Handle(OrderAndPaymentCommand request, CancellationToken cancellationToken)
{
    await using var transaction = await _uow.BeginTransactionAsync(cancellationToken);
    try
    {
        var order = new Order { ... };
        await _orderRepository.AddAsync(order, cancellationToken);

        var payment = new Payment { OrderId = order.Id, ... };
        await _paymentRepository.AddAsync(payment, cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);   // persist both
        await transaction.CommitAsync(cancellationToken);
        return Result<Guid>.Success(order.Id);
    }
    catch
    {
        await transaction.RollbackAsync(cancellationToken);
        throw;
    }
    // If you never call CommitAsync, disposing the transaction rolls back.
}
```

## Summary

| Role            | Type                  | Responsibility                                      |
|-----------------|-----------------------|-----------------------------------------------------|
| **DbContext**   | Scoped, per module    | Tracks entities; one instance shared in a request.  |
| **Repository**  | Uses same DbContext   | Add/Update/Delete/Get (in-memory tracking).          |
| **Unit of Work**| Wraps same DbContext  | `SaveChangesAsync()` to persist; `BeginTransactionAsync()` for explicit transactions. |

Same context → repository and unit of work work on the same logical “session” and transaction.
