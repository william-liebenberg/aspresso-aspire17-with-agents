using System.Text.Json.Serialization;
using Aspresso.OrdersApi;
using Aspresso.OrdersApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<CoffeeDb>("coffeedb");
builder.AddRedisOutputCache("cache");

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<HappyHourOptions>(builder.Configuration.GetSection("HappyHour"));
builder.Services.AddHttpClient<BaristaClient>(client => client.BaseAddress = new("https+http://barista"));
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<CoffeeShopTools>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseOutputCache();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    await CoffeeDbSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<CoffeeDb>());
}

app.MapGet("/", () => "☕ Aspresso orders-api is brewing. Try /menu.");

app.MapGet("/menu", (MenuService menu, CancellationToken cancellationToken) => menu.GetMenuAsync(cancellationToken))
    .CacheOutput();

app.MapPost("/orders", async (PlaceOrderRequest request, OrderService orders, CancellationToken cancellationToken) =>
    await orders.PlaceOrderAsync(request, cancellationToken) is { } order
        ? Results.Ok(order)
        : Results.Problem($"Unknown drink '{request.DrinkSlug}' or milk '{request.MilkSlug}'.", statusCode: StatusCodes.Status400BadRequest));

app.MapGet("/orders/board", (OrderService orders, CancellationToken cancellationToken) => orders.GetBoardAsync(cancellationToken));

app.MapGet("/orders/{id:int}", async (int id, OrderService orders, CancellationToken cancellationToken) =>
    await orders.GetOrderAsync(id, cancellationToken) is { } order ? Results.Ok(order) : Results.NotFound());

app.MapPost("/admin/morning-rush", (OrderService orders, MenuService menu, CancellationToken cancellationToken) =>
    orders.MorningRushAsync(menu, cancellationToken));

app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Run();
