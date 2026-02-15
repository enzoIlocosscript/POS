using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Customer.Infrastructure;

/// <summary>
/// Registers Customer module infrastructure (persistence, DbContext, repositories, external services).
/// Called by the host in Program.cs via AddCustomerInfrastructure().
/// Add DbContext, repository implementations, and other concrete dependencies here when you add entities.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence and other infrastructure for the Customer module.
    /// Example: AddDbContext&lt;CustomerDbContext&gt;, AddScoped&lt;ICustomerRepository, CustomerRepository&gt;, etc.
    /// </summary>
    public static IServiceCollection AddCustomerInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
