using FunctionApp1.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    // Configure the Azure Functions runtime
    .ConfigureFunctionsWorkerDefaults()

    // Register services (DI)
    .ConfigureServices(services =>
    {
        // Application Insights telemetry (optional)
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Register your Teams notification service
        services.AddSingleton<ITeamsNotificationService, TeamsNotificationService>();
    })

    .Build();

// Run the function host
host.Run();
