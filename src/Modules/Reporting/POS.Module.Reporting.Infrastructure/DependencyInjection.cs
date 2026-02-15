using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Reporting.Infrastructure;

/// <summary>
/// Registers Reporting module infrastructure (persistence, DbContext, repositories, external services).
/// Called by the host in Program.cs via AddReportingInfrastructure().
/// Add DbContext, repository implementations, and other concrete dependencies here when you add entities.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence and other infrastructure for the Reporting module.
    /// Example: AddDbContext&lt;ReportingDbContext&gt;, read models, or external report services.
    /// </summary>
    public static IServiceCollection AddReportingInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
