using System.Reflection;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace POS.Module.Reporting.Application;

/// <summary>
/// Registers Reporting module application-layer services (CQRS, MediatR, MassTransit consumers).
/// Called by the host in Program.cs via AddReportingApplication().
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers MediatR command/query handlers from this assembly so the API controllers can send requests.
    /// </summary>
    public static IServiceCollection AddReportingApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        return services;
    }

    /// <summary>
    /// Registers MassTransit consumers from this assembly. Called by the host when configuring the bus.
    /// Add message consumers in the Consumers/ folder and they will be discovered here.
    /// </summary>
    public static void AddReportingConsumers(this IRegistrationConfigurator configurator)
    {
        configurator.AddConsumers(Assembly.GetExecutingAssembly());
    }
}
