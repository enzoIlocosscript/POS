using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Inventory.Infrastructure;

/// <summary>
/// Registers Inventory module infrastructure (persistence, DbContext, repositories, external services).
/// Called by the host in Program.cs via AddInventoryInfrastructure().
/// Add DbContext, repository implementations, and other concrete dependencies here when you add entities.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence and other infrastructure for the Inventory module.
    /// Example: AddDbContext&lt;InventoryDbContext&gt;, AddScoped&lt;IProductRepository, ProductRepository&gt;, etc.
    /// </summary>
    public static IServiceCollection AddInventoryInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
