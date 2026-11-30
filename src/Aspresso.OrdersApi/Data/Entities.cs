namespace Aspresso.OrdersApi.Data;

public sealed class Drink
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required string Emoji { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public int Shots { get; set; }
    public int MilkMl { get; set; }
    public int BeanId { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
}

public sealed class Ingredient
{
    public int Id { get; set; }
    public int DrinkId { get; set; }
    public required string Name { get; set; }
    public required string Amount { get; set; }
}

public sealed class MilkOption
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public decimal ExtraCost { get; set; }
    public int StockMl { get; set; }
}

public sealed class BeanInventory
{
    public int Id { get; set; }
    public required string Origin { get; set; }
    public required string Roast { get; set; }
    public int GramsInStock { get; set; }
}

public enum OrderStatus
{
    Brewing,
    Ready,
    Spilled,
}

public sealed class Order
{
    public int Id { get; set; }
    public required string CustomerName { get; set; }
    public int DrinkId { get; set; }
    public Drink? Drink { get; set; }
    public string? MilkSlug { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Price { get; set; }
    public DateTimeOffset PlacedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}
