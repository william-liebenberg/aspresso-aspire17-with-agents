using Aspire.Hosting;
using Microsoft.Extensions.Logging;

namespace Aspresso.Tests;

/// <summary>
/// Starts the whole Aspresso AppHost (Postgres included, so Docker must run) once for all the tests of a class,
/// with a throwaway database: the tests neither read nor change the orders of the demo's data volume.
/// </summary>
public sealed class AspressoAppFixture : IAsyncLifetime
{
    // The first run pulls the Postgres images, which can take a few minutes.
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(5);

    private DistributedApplication? app;

    public DistributedApplication App => app ?? throw new InvalidOperationException("The app has not started.");

    public HttpClient CreateOrdersClient() => App.CreateHttpClient("orders-api");

    public async ValueTask InitializeAsync()
    {
        using var cancellation = new CancellationTokenSource(StartupTimeout);
        var cancellationToken = cancellation.Token;

        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Aspresso_AppHost>(cancellationToken);
        appHost.Services.AddLogging(logging =>
        {
            logging.SetMinimumLevel(LogLevel.Debug);
            logging.AddFilter(appHost.Environment.ApplicationName, LogLevel.Debug);
            logging.AddFilter("Aspire.", LogLevel.Debug);
        });
        appHost.Services.ConfigureHttpClientDefaults(clientBuilder => clientBuilder.AddStandardResilienceHandler());

        foreach (var postgres in appHost.Resources.OfType<PostgresServerResource>())
        {
            foreach (var volume in postgres.Annotations.OfType<ContainerMountAnnotation>().ToList())
            {
                postgres.Annotations.Remove(volume);
            }
        }

        app = await appHost.BuildAsync(cancellationToken);
        await app.StartAsync(cancellationToken);
        await app.ResourceNotifications.WaitForResourceHealthyAsync("orders-api", cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (app is not null)
        {
            await app.DisposeAsync();
        }
    }
}
