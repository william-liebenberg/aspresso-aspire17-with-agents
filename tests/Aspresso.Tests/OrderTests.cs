namespace Aspresso.Tests;

public sealed class OrderTests(AspressoAppFixture fixture) : IClassFixture<AspressoAppFixture>
{
    [Fact]
    public async Task WholeMilkLatteIsReady()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var orders = fixture.CreateOrdersClient();

        using var response = await orders.PostAsJsonAsync("/orders",
            new { customerName = "Test", drinkSlug = "latte", milkSlug = "whole" }, cancellationToken);

        response.EnsureSuccessStatusCode();
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>(cancellationToken);
        Assert.Equal("Ready", order?.Status);
    }

    private sealed record OrderResponse(int Id, string Drink, string? Milk, string Status);
}
