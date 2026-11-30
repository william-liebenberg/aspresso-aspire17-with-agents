using System.Diagnostics;
using Aspresso.Barista;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<RecipeBook>();

var app = builder.Build();

app.UseExceptionHandler();

var brewing = new ActivitySource(Extensions.BrewingActivitySourceName);

app.MapGet("/", () => "☕ The barista is ready. POST /brew to make a drink.");

app.MapPost("/brew", async (BrewRequest request, RecipeBook recipes, ILogger<Program> logger, CancellationToken cancellationToken) =>
{
    // Check the recipe before touching the machine.
    var milk = request.MilkSlug is null ? null : recipes.GetMilk(request.MilkSlug);
    var started = Stopwatch.GetTimestamp();

    for (var shot = 1; shot <= request.Shots; shot++)
    {
        using var pulling = brewing.StartActivity("pulling shot");
        pulling?.SetTag("aspresso.order_id", request.OrderId);
        pulling?.SetTag("aspresso.shot", shot);
        await Task.Delay(Random.Shared.Next(80, 160), cancellationToken);
    }

    if (milk is not null)
    {
        using var steaming = brewing.StartActivity("steaming milk");
        steaming?.SetTag("aspresso.order_id", request.OrderId);
        steaming?.SetTag("aspresso.milk", request.MilkSlug);
        steaming?.SetTag("aspresso.steam_celsius", milk.Steam);
        await Task.Delay(Random.Shared.Next(120, 220), cancellationToken);
    }

    var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
    logger.LogInformation("Brewed order {OrderId}: {Drink} with {Milk} in {BrewMilliseconds} ms",
        request.OrderId, request.DrinkSlug, request.MilkSlug ?? "no milk", Math.Round(elapsed));
    return new BrewResult(request.OrderId, Math.Round(elapsed));
});

app.MapDefaultEndpoints();

app.Run();

public sealed record BrewRequest(int OrderId, string DrinkSlug, int Shots, string? MilkSlug);

public sealed record BrewResult(int OrderId, double BrewMilliseconds);
