using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Purchasing.Infrastructure;

/// <summary>
/// Registers Purchasing module infrastructure (persistence, DbContext, repositories, external services).
/// Called by the host in Program.cs via AddPurchasingInfrastructure().
/// Add DbContext, repository implementations, and other concrete dependencies here when you add entities.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence and other infrastructure for the Purchasing module.
    /// Example: AddDbContext&lt;PurchasingDbContext&gt;, AddScoped&lt;ISupplierRepository, SupplierRepository&gt;, etc.
    /// </summary>
    public static IServiceCollection AddPurchasingInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
