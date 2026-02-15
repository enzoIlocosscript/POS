using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Identity.Infrastructure;

/// <summary>
/// Registers Identity module infrastructure (persistence, DbContext, repositories, external services).
/// Called by the host in Program.cs via AddIdentityInfrastructure().
/// Add DbContext, repository implementations, and other concrete dependencies here when you add entities.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence and other infrastructure for the Identity module.
    /// Example: AddDbContext&lt;IdentityDbContext&gt;, AddScoped&lt;IUserRepository, UserRepository&gt;, etc.
    /// </summary>
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
    {
        // DbContext, repositories, etc. when entities exist
        return services;
    }
}
