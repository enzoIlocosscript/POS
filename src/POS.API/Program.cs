using MediatR;
using MassTransit;
using POS.Module.Identity.Application;
using POS.Module.Identity.Infrastructure;
using POS.Module.Inventory.Application;
using POS.Module.Inventory.Infrastructure;
using POS.Module.Sales.Application;
using POS.Module.Sales.Infrastructure;
using POS.Module.Purchasing.Application;
using POS.Module.Purchasing.Infrastructure;
using POS.Module.Reporting.Application;
using POS.Module.Reporting.Infrastructure;
using POS.Module.Customer.Application;
using POS.Module.Customer.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddApplicationPart(typeof(POS.Module.Identity.Api.Controllers.IdentityController).Assembly)
    .AddApplicationPart(typeof(POS.Module.Inventory.Api.Controllers.InventoryController).Assembly)
    .AddApplicationPart(typeof(POS.Module.Sales.Api.Controllers.SalesController).Assembly)
    .AddApplicationPart(typeof(POS.Module.Purchasing.Api.Controllers.PurchasingController).Assembly)
    .AddApplicationPart(typeof(POS.Module.Reporting.Api.Controllers.ReportingController).Assembly)
    .AddApplicationPart(typeof(POS.Module.Customer.Api.Controllers.CustomerController).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "POS API", Version = "v1" });
});

// Modules: Application + Infrastructure
builder.Services.AddIdentityApplication().AddIdentityInfrastructure();
builder.Services.AddInventoryApplication().AddInventoryInfrastructure();
builder.Services.AddSalesApplication().AddSalesInfrastructure();
builder.Services.AddPurchasingApplication().AddPurchasingInfrastructure();
builder.Services.AddReportingApplication().AddReportingInfrastructure();
builder.Services.AddCustomerApplication().AddCustomerInfrastructure();

// MediatR: all module Application assemblies
var applicationAssemblies = new[]
{
    typeof(POS.Module.Identity.Application.DependencyInjection).Assembly,
    typeof(POS.Module.Inventory.Application.DependencyInjection).Assembly,
    typeof(POS.Module.Sales.Application.DependencyInjection).Assembly,
    typeof(POS.Module.Purchasing.Application.DependencyInjection).Assembly,
    typeof(POS.Module.Reporting.Application.DependencyInjection).Assembly,
    typeof(POS.Module.Customer.Application.DependencyInjection).Assembly
};
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(applicationAssemblies));

// MassTransit with RabbitMQ (connection string from appsettings ConnectionStrings:RabbitMQ)
builder.Services.AddMassTransit(x =>
{
    x.AddIdentityConsumers();
    x.AddInventoryConsumers();
    x.AddSalesConsumers();
    x.AddPurchasingConsumers();
    x.AddReportingConsumers();
    x.AddCustomerConsumers();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("RabbitMQ"));
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "POS API v1"));

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.Run();
