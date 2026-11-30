namespace Aspresso.Web;

public sealed class OrdersApiClient(HttpClient httpClient)
{
    public async Task<Menu> GetMenuAsync(CancellationToken cancellationToken = default) =>
        (await httpClient.GetFromJsonAsync<Menu>("/menu", cancellationToken))!;

    public async Task<CoffeeOrder> PlaceOrderAsync(string customerName, string drinkSlug, string? milkSlug,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("/orders", new { customerName, drinkSlug, milkSlug }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CoffeeOrder>(cancellationToken))!;
    }

    public async Task<CoffeeOrder[]> GetBoardAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<CoffeeOrder[]>("/orders/board", cancellationToken) ?? [];
}

public sealed record Menu(MenuDrink[] Drinks, MenuMilk[] Milks, decimal HappyHourDiscount);

public sealed record MenuDrink(string Slug, string Name, string Emoji, string Description, decimal Price, bool HasMilk,
    MenuIngredient[] Ingredients);

public sealed record MenuIngredient(string Name, string Amount);

public sealed record MenuMilk(string Slug, string Name, decimal ExtraCost);

public sealed record CoffeeOrder(int Id, string CustomerName, string Drink, string Emoji, string? Milk, string Status,
    decimal Price, DateTimeOffset PlacedAt, DateTimeOffset? CompletedAt);
