# POS — Point of Sale

Modular .NET 10 API for a Point of Sale system. Built with **Clean Architecture**, **CQRS** (MediatR), **MassTransit** (RabbitMQ), and a **modular monolith** structure so each business area lives in its own module.

---

## Tech stack

| Area | Technology |
|------|------------|
| Runtime | .NET 10 |
| API | ASP.NET Core (minimal host + controllers) |
| CQRS | MediatR (commands/queries and handlers) |
| Messaging | MassTransit + RabbitMQ |
| Persistence | Entity Framework Core (per-module DbContext) |
| Docs | Swagger / OpenAPI |

---

## Solution structure

```
POS/
├── POS.sln
├── src/
│   ├── POS.API/                    # Host: config, DI, Swagger, health
│   │   ├── Program.cs
│   │   ├── appsettings.json        # Not committed; use appsettings.Example.json as template
│   │   └── appsettings.Example.json
│   │
│   ├── POS.Shared/                 # Shared kernel
│   │   ├── Abstractions/           # IRepository<T>, IUnitOfWork, IUnitOfWorkTransaction, Result<T>
│   │   ├── Infrastructure/         # BaseRepository<TContext,TEntity>, UnitOfWork<TContext>, UnitOfWorkTransaction
│   │   └── README.RepositoryAndUnitOfWork.md
│   │
│   └── Modules/
│       ├── Identity/               # Users, Roles, Auth
│       ├── Inventory/              # Products, Stock, StockMovements
│       ├── Sales/                  # Transactions, LineItems, Receipts
│       ├── Purchasing/             # Suppliers, PurchaseOrders
│       ├── Reporting/
│       └── Customer/
```

Each module follows the same layout:

```
Modules/{ModuleName}/
├── POS.Module.{Module}.Domain/           # Entities, value objects (no dependencies)
├── POS.Module.{Module}.Application/      # CQRS: Commands, Queries, Handlers, Interfaces, Consumers
│   └── DependencyInjection.cs            # MediatR + MassTransit consumer discovery
├── POS.Module.{Module}.Infrastructure/   # DbContext, repositories, persistence
│   ├── Persistence/
│   └── DependencyInjection.cs            # DbContext, UnitOfWork, repositories (when added)
└── POS.Module.{Module}.Api/              # Controllers (API surface for this module)
    └── Controllers/
```

- **Domain** — Entities only; no external references.
- **Application** — Use cases: MediatR handlers, interfaces, MassTransit consumers. References Shared + Domain.
- **Infrastructure** — Concrete persistence (DbContext, `UnitOfWork<TContext>`, repositories). References Application.
- **Api** — Controllers that send MediatR requests into the Application layer. References Application.

The host (**POS.API**) references all module **Api** and **Infrastructure** projects and registers them (controllers via `AddApplicationPart`, services via each module’s `AddXxxApplication` / `AddXxxInfrastructure`).

---

## Modules and API routes

| Module | API route prefix | Areas |
|--------|------------------|--------|
| Identity | `api/identity` | Users, Roles, Auth |
| Inventory | `api/inventory` | Products, Stock, StockMovements |
| Sales | `api/sales` | Transactions, LineItems, Receipts |
| Purchasing | `api/purchasing` | Suppliers, PurchaseOrders |
| Reporting | `api/reporting` | Reports |
| Customer | `api/customer` | Customer management |

---

## Configuration

Configuration is read from **appsettings.json** (and environment-specific files). **Do not commit** `appsettings.json`; it is in `.gitignore`. Use **appsettings.Example.json** as a template and copy it to `appsettings.json` locally.

Example connection strings (customize in your local `appsettings.json`):

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=pos;Username=...;Password=...",
    "Redis": "localhost:6379,password=...,abortConnect=false",
    "RabbitMQ": "amqp://user:password@localhost:5672/"
  }
}
```

---

## Running the project

**Prerequisites:** .NET 10 SDK, PostgreSQL (optional until you add persistence), RabbitMQ (optional until you use messaging), Redis (optional).

1. Clone the repo and copy the example config:
   ```bash
   cp src/POS.API/appsettings.Example.json src/POS.API/appsettings.json
   ```
2. Edit `src/POS.API/appsettings.json` with your connection strings and settings.
3. Restore and run:
   ```bash
   dotnet restore
   dotnet run --project src/POS.API/POS.API.csproj
   ```
4. Open Swagger: `https://localhost:7xxx/swagger` (or the URL shown in the console).
5. Health check: `GET /health`.

---

## Shared: Repository and Unit of Work

- **IRepository&lt;T&gt;** — Contract for get/add/update/delete; implementations use a shared `DbContext`.
- **IUnitOfWork** — Contract for `SaveChangesAsync` and `BeginTransactionAsync`.
- **BaseRepository&lt;TContext, TEntity&gt;** and **UnitOfWork&lt;TContext&gt;** in **POS.Shared** implement these and share the same `TContext` (DbContext) per request.

Register **DbContext**, **UnitOfWork&lt;YourDbContext&gt;**, and repositories in each module’s **Infrastructure** `DependencyInjection.cs` only (not in Application). See **src/POS.Shared/README.RepositoryAndUnitOfWork.md** for registration and usage with handlers and transactions.

---

## Building and testing

```bash
dotnet build
# Run API
dotnet run --project src/POS.API/POS.API.csproj
```

---

## License and contributing

Private/repository-specific. Adjust as needed for your team.
