using Microsoft.EntityFrameworkCore;

namespace Aspresso.OrdersApi.Data;

public static class CoffeeDbSeeder
{
    public static async Task SeedAsync(CoffeeDb db, CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);
        if (await db.Drinks.AnyAsync(cancellationToken))
        {
            return;
        }

        BeanInventory[] beans =
        [
            new() { Origin = "Ethiopia Yirgacheffe", Roast = "light", GramsInStock = 4_000 },
            new() { Origin = "Colombia Huila", Roast = "medium", GramsInStock = 6_000 },
            new() { Origin = "Brazil Santos", Roast = "dark", GramsInStock = 5_000 },
        ];
        db.BeanInventory.AddRange(beans);

        db.MilkOptions.AddRange(
            new MilkOption { Slug = "whole", Name = "Whole milk", ExtraCost = 0m, StockMl = 20_000 },
            new MilkOption { Slug = "skim", Name = "Skim milk", ExtraCost = 0m, StockMl = 8_000 },
            new MilkOption { Slug = "oat-milk", Name = "Oat milk", ExtraCost = 0.60m, StockMl = 12_000 });

        await db.SaveChangesAsync(cancellationToken);
        int ethiopia = beans[0].Id, colombia = beans[1].Id, brazil = beans[2].Id;

        db.Drinks.AddRange(
            Drink("espresso", "Espresso", "☕", "A single shot, short and bold.", 2.80m, shots: 1, milkMl: 0, brazil,
                ("Espresso", "1 shot")),
            Drink("doppio", "Doppio", "☕", "Two shots for the 9 AM stand-up.", 3.40m, shots: 2, milkMl: 0, brazil,
                ("Espresso", "2 shots")),
            Drink("americano", "Americano", "🫖", "Espresso lengthened with hot water.", 3.60m, shots: 2, milkMl: 0, colombia,
                ("Espresso", "2 shots"), ("Hot water", "180 ml")),
            Drink("cortado", "Cortado", "🥛", "Equal parts espresso and warm milk.", 3.80m, shots: 2, milkMl: 60, colombia,
                ("Espresso", "2 shots"), ("Steamed milk", "60 ml")),
            Drink("flat-white", "Flat white", "🤍", "Velvety microfoam over a double shot.", 4.20m, shots: 2, milkMl: 150, ethiopia,
                ("Espresso", "2 shots"), ("Steamed milk", "150 ml"), ("Microfoam", "thin layer")),
            Drink("cappuccino", "Cappuccino", "☁️", "A third espresso, a third milk, a third foam.", 4.20m, shots: 2, milkMl: 150, colombia,
                ("Espresso", "2 shots"), ("Steamed milk", "100 ml"), ("Milk foam", "50 ml"), ("Cocoa dust", "a pinch")),
            Drink("latte", "Latte", "🥛", "Mild and milky, the crowd favourite.", 4.50m, shots: 1, milkMl: 240, ethiopia,
                ("Espresso", "1 shot"), ("Steamed milk", "240 ml"), ("Milk foam", "1 cm")),
            Drink("mocha", "Mocha", "🍫", "Latte meets hot chocolate.", 4.90m, shots: 2, milkMl: 200, brazil,
                ("Espresso", "2 shots"), ("Dark chocolate", "30 g"), ("Steamed milk", "200 ml"), ("Whipped cream", "a swirl")));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Drink Drink(string slug, string name, string emoji, string description, decimal price,
        int shots, int milkMl, int beanId, params (string Name, string Amount)[] ingredients) => new()
    {
        Slug = slug,
        Name = name,
        Emoji = emoji,
        Description = description,
        Price = price,
        Shots = shots,
        MilkMl = milkMl,
        BeanId = beanId,
        Ingredients = [.. ingredients.Select(i => new Ingredient { Name = i.Name, Amount = i.Amount })],
    };
}
