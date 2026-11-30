namespace Aspresso.Barista;

public sealed record MilkRecipe(int Steam);

public sealed class RecipeBook
{
    // DEMO: act 2
    private static readonly Dictionary<string, MilkRecipe> Milks = new()
    {
        ["whole"] = new(Steam: 65), ["skim"] = new(Steam: 60), ["oat"] = new(Steam: 55),
    };

    public MilkRecipe GetMilk(string slug) => Milks[slug];
}
