using System.Diagnostics;
using Aspresso.OrdersApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Aspresso.OrdersApi;

public sealed class OrderService(CoffeeDb db, BaristaClient barista, IOptions<HappyHourOptions> happyHour, ILogger<OrderService> logger)
{
    private const int GramsPerShot = 9;

    /// <summary>Places an order and has the barista brew it. Returns null when the drink or the milk is unknown.</summary>
    public async Task<OrderDto?> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var drink = await db.Drinks.SingleOrDefaultAsync(d => d.Slug == request.DrinkSlug, cancellationToken);
        if (drink is null)
        {
            return null;
        }

        MilkOption? milk = null;
        if (drink.MilkMl > 0)
        {
            var milkSlug = string.IsNullOrWhiteSpace(request.MilkSlug) ? "whole" : request.MilkSlug;
            milk = await db.MilkOptions.SingleOrDefaultAsync(m => m.Slug == milkSlug, cancellationToken);
            if (milk is null)
            {
                return null;
            }
        }

        var order = new Order
        {
            CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? "Guest" : request.CustomerName.Trim(),
            DrinkId = drink.Id,
            MilkSlug = milk?.Slug,
            Status = OrderStatus.Brewing,
            Price = MenuService.ApplyDiscount(drink.Price + (milk?.ExtraCost ?? 0m), happyHour.Value.Discount),
            PlacedAt = DateTimeOffset.UtcNow,
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Order {OrderId}: {Drink} with {Milk} for {Customer}",
            order.Id, drink.Slug, milk?.Slug ?? "no milk", order.CustomerName);

        try
        {
            var brew = await barista.BrewAsync(new BrewRequest(order.Id, drink.Slug, drink.Shots, milk?.Slug), cancellationToken);

            order.Status = OrderStatus.Ready;
            if (milk is not null)
            {
                milk.StockMl -= drink.MilkMl;
            }

            var beans = await db.BeanInventory.SingleAsync(b => b.Id == drink.BeanId, cancellationToken);
            beans.GramsInStock -= drink.Shots * GramsPerShot;

            logger.LogInformation("Order {OrderId} is ready after {BrewMilliseconds} ms", order.Id, brew.BrewMilliseconds);
        }
        catch (HttpRequestException ex)
        {
            order.Status = OrderStatus.Spilled;
            Activity.Current?.AddException(ex);
            Activity.Current?.SetStatus(ActivityStatusCode.Error, "Order spilled");
            logger.LogError(ex, "Order {OrderId} spilled: the barista could not brew {Drink} with {Milk}",
                order.Id, drink.Slug, milk?.Slug ?? "no milk");
        }

        order.CompletedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return OrderDto.From(order, drink);
    }

    public async Task<OrderDto?> GetOrderAsync(int id, CancellationToken cancellationToken)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Drink).SingleOrDefaultAsync(o => o.Id == id, cancellationToken);
        return order is null ? null : OrderDto.From(order, order.Drink!);
    }

    public async Task<IReadOnlyList<OrderDto>> GetBoardAsync(CancellationToken cancellationToken)
    {
        var orders = await db.Orders.AsNoTracking().Include(o => o.Drink)
            .OrderByDescending(o => o.Id)
            .Take(12)
            .ToListAsync(cancellationToken);
        return [.. orders.Select(o => OrderDto.From(o, o.Drink!))];
    }

    /// <summary>Simulates the 8 AM queue: twelve customers order, some of them with oat milk.</summary>
    public async Task<MorningRushResult> MorningRushAsync(MenuService menuService, CancellationToken cancellationToken)
    {
        string[] customers = ["Ada", "Grace", "Linus", "Margaret", "Alan", "Barbara", "Dennis", "Frances", "Ken", "Radia", "Anders", "Scott"];
        string[] milks = ["whole", "oat-milk", "skim", "whole"];

        var menu = await menuService.GetMenuAsync(cancellationToken);
        var results = new List<OrderDto>();
        for (var i = 0; i < customers.Length; i++)
        {
            var drink = menu.Drinks[Random.Shared.Next(menu.Drinks.Count)];
            var order = await PlaceOrderAsync(new PlaceOrderRequest(customers[i], drink.Slug, milks[i % milks.Length]), cancellationToken);
            results.Add(order!);
        }

        return new MorningRushResult(results.Count,
            results.Count(o => o.Status == OrderStatus.Ready),
            results.Count(o => o.Status == OrderStatus.Spilled));
    }
}
