#pragma warning disable ASPIREPOSTGRES001 // Postgres MCP is experimental

var builder = DistributedApplication.CreateBuilder(args);

var happyHour = builder.AddParameter("happy-hour-discount").AsOptional();

var coffeeDb = builder.AddPostgres("postgres").WithDataVolume()
    .AddDatabase("coffeedb");
coffeeDb.WithPostgresMcp();

var cache = builder.AddRedis("cache");

var barista = builder.AddDotnetProject("barista", "../Aspresso.Barista/Aspresso.Barista.csproj")
    .WithHttpHealthCheck("/health");

var orders = builder.AddDotnetProject("orders-api", "../Aspresso.OrdersApi/Aspresso.OrdersApi.csproj")
    .WithReference(coffeeDb).WaitFor(coffeeDb)
    .WithReference(barista).WaitFor(barista)
    .WithReference(cache).WaitFor(cache)
    .WithEnvironment("HappyHour__Discount", happyHour)
    .WithHttpHealthCheck("/health")
    .WithMcpServer("/mcp")
    .WithHttpCommand("/admin/morning-rush", "☕ Morning rush", commandName: "morning-rush");

builder.AddDotnetProject("web", "../Aspresso.Web/Aspresso.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(orders).WaitFor(orders);

builder.Build().Run();
