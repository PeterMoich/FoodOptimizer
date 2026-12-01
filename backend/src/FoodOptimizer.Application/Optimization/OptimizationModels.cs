namespace FoodOptimizer.Application.Optimization;

/// <summary>A recipe as the optimizer sees it: a name, how many people it feeds and what it needs.</summary>
/// <param name="Name">Unique recipe name.</param>
/// <param name="Feeds">People fed by one batch.</param>
/// <param name="Ingredients">Ingredient name mapped to the units one batch needs.</param>
public sealed record RecipeDefinition(string Name, int Feeds, IReadOnlyDictionary<string, int> Ingredients);

/// <summary>One combination of dishes and what it leaves behind.</summary>
/// <param name="Dishes">Recipe name mapped to the number of batches made (only recipes made at least once).</param>
/// <param name="PeopleFed">Total people fed by this combination.</param>
/// <param name="Leftovers">Ingredient name mapped to the units left unused.</param>
public sealed record MealPlan(
    IReadOnlyDictionary<string, int> Dishes,
    int PeopleFed,
    IReadOnlyDictionary<string, int> Leftovers)
{
    public int TotalLeftover => Leftovers.Values.Sum();

    public int Variety => Dishes.Count;

    /// <summary>Stable text form, e.g. "Burger x2, Pizza x2".</summary>
    public string Signature => string.Join(", ", Dishes.Select(d => $"{d.Key} x{d.Value}"));
}

/// <summary>The outcome of an optimization run.</summary>
/// <param name="MaxPeopleFed">The highest number of people any combination can feed.</param>
/// <param name="Plans">Every combination that reaches <paramref name="MaxPeopleFed"/>, least waste first.</param>
/// <param name="IsTruncated">True when there were more tied plans than the requested limit.</param>
public sealed record OptimizationResult(int MaxPeopleFed, IReadOnlyList<MealPlan> Plans, bool IsTruncated);
