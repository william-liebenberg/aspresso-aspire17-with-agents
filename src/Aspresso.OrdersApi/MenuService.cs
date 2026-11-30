using Aspresso.OrdersApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Aspresso.OrdersApi;

public sealed class MenuService(CoffeeDb db, IOptions<HappyHourOptions> happyHour)
{
    public async Task<MenuDto> GetMenuAsync(CancellationToken cancellationToken)
    {
        var drinks = await db.Drinks.AsNoTracking()
            .Include(d => d.Ingredients)
            .OrderBy(d => d.Price).ThenBy(d => d.Name)
            .ToListAsync(cancellationToken);

        var milks = await db.MilkOptions.AsNoTracking().OrderBy(m => m.Id).ToListAsync(cancellationToken);
        var discount = happyHour.Value.Discount;

        return new MenuDto(
            [.. drinks.Select(d => new MenuDrinkDto(d.Slug, d.Name, d.Emoji, d.Description, ApplyDiscount(d.Price, discount),
                d.MilkMl > 0, [.. d.Ingredients.Select(i => new IngredientDto(i.Name, i.Amount))]))],
            [.. milks.Select(m => new MenuMilkDto(m.Slug, m.Name, m.ExtraCost))],
            discount);
    }

    public static decimal ApplyDiscount(decimal price, decimal discount) => Math.Round(price * (1 - discount), 2);
}
