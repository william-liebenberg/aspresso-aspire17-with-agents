using Aspresso.OrdersApi.Data;

namespace Aspresso.OrdersApi;

public sealed record MenuDto(IReadOnlyList<MenuDrinkDto> Drinks, IReadOnlyList<MenuMilkDto> Milks, decimal HappyHourDiscount);

public sealed record MenuDrinkDto(string Slug, string Name, string Emoji, string Description, decimal Price, bool HasMilk,
    IReadOnlyList<IngredientDto> Ingredients);

public sealed record IngredientDto(string Name, string Amount);

public sealed record MenuMilkDto(string Slug, string Name, decimal ExtraCost);

public sealed record PlaceOrderRequest(string CustomerName, string DrinkSlug, string? MilkSlug);

public sealed record OrderDto(int Id, string CustomerName, string Drink, string Emoji, string? Milk, OrderStatus Status,
    decimal Price, DateTimeOffset PlacedAt, DateTimeOffset? CompletedAt)
{
    public static OrderDto From(Order order, Drink drink) => new(order.Id, order.CustomerName, drink.Name, drink.Emoji,
        order.MilkSlug, order.Status, order.Price, order.PlacedAt, order.CompletedAt);
}

public sealed record MorningRushResult(int Placed, int Ready, int Spilled);

public sealed record BrewRequest(int OrderId, string DrinkSlug, int Shots, string? MilkSlug);

public sealed record BrewResult(int OrderId, double BrewMilliseconds);

public sealed class HappyHourOptions
{
    /// <summary>Discount between 0 and 1, from the optional AppHost parameter "happy-hour-discount".</summary>
    public decimal Discount { get; set; }
}
