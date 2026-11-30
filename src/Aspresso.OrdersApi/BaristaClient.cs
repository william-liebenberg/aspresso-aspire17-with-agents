namespace Aspresso.OrdersApi;

public sealed class BaristaClient(HttpClient httpClient)
{
    public async Task<BrewResult> BrewAsync(BrewRequest request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("/brew", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<BrewResult>(cancellationToken))!;
    }
}
