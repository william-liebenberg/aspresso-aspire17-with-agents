using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace Aspresso.OrdersApi.Data;

public sealed partial class CoffeeDb(DbContextOptions<CoffeeDb> options) : DbContext(options)
{
    public DbSet<Drink> Drinks => Set<Drink>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<MilkOption> MilkOptions => Set<MilkOption>();
    public DbSet<BeanInventory> BeanInventory => Set<BeanInventory>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Drink>().HasIndex(d => d.Slug).IsUnique();
        modelBuilder.Entity<MilkOption>().HasIndex(m => m.Slug).IsUnique();
        modelBuilder.Entity<Order>().Property(o => o.Status).HasConversion<string>();

        // snake_case tables and columns, so SQL written by people and agents stays simple:
        // SELECT name FROM drinks, not SELECT "Name" FROM "Drinks".
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));
            }
        }
    }

    private static string ToSnakeCase(string name) => UpperCaseLetter().Replace(name, "_$1").ToLowerInvariant();

    [GeneratedRegex("(?<=[a-z0-9])([A-Z])")]
    private static partial Regex UpperCaseLetter();
}
