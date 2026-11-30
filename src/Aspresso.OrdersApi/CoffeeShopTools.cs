using System.ComponentModel;
using Aspresso.OrdersApi.Data;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace Aspresso.OrdersApi;

/// <summary>MCP tools of the coffee shop, served at /mcp and proxied to agents by Aspire (WithMcpServer).</summary>
[McpServerToolType]
public sealed class CoffeeShopTools(CoffeeDb db)
{
    [McpServerTool(Name = "get_order_status", ReadOnly = true)]
    [Description("Gets an Aspresso order by id: drink, milk, status (Brewing, Ready or Spilled), price and times.")]
    public async Task<OrderDto?> GetOrderStatus([Description("The order id.")] int orderId, CancellationToken cancellationToken)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Drink).SingleOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        return order is null ? null : OrderDto.From(order, order.Drink!);
    }

    [McpServerTool(Name = "get_bean_inventory", ReadOnly = true)]
    [Description("Lists the coffee beans in stock: origin, roast and grams left.")]
    public async Task<IReadOnlyList<BeanInventory>> GetBeanInventory(CancellationToken cancellationToken) =>
        await db.BeanInventory.AsNoTracking().OrderBy(b => b.Id).ToListAsync(cancellationToken);

    [McpServerTool(Name = "get_top_drinks", ReadOnly = true)]
    [Description("Gets today's most ordered drinks (UTC day), with the number of orders, ready and spilled.")]
    public async Task<IReadOnlyList<TopDrink>> GetTopDrinks([Description("How many drinks to return.")] int count = 3,
        CancellationToken cancellationToken = default)
    {
        var today = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
        return await db.Orders.AsNoTracking()
            .Where(o => o.PlacedAt >= today)
            .GroupBy(o => o.Drink!.Name)
            .Select(g => new TopDrink(g.Key, g.Count(),
                g.Count(o => o.Status == OrderStatus.Ready),
                g.Count(o => o.Status == OrderStatus.Spilled)))
            .OrderByDescending(t => t.Orders)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public sealed record TopDrink(string Drink, int Orders, int Ready, int Spilled);
}
