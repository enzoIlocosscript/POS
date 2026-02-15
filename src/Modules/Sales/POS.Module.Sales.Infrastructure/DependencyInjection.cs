using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Sales.Infrastructure;

/// <summary>
/// Registers Sales module infrastructure (persistence, DbContext, repositories, external services).
/// Called by the host in Program.cs via AddSalesInfrastructure().
/// Add DbContext, repository implementations, and other concrete dependencies here when you add entities.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence and other infrastructure for the Sales module.
    /// Example: AddDbContext&lt;SalesDbContext&gt;, AddScoped&lt;ITransactionRepository, TransactionRepository&gt;, etc.
    /// </summary>
    public static IServiceCollection AddSalesInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
