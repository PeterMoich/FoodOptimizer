using FoodOptimizer.Application.Optimization;

namespace FoodOptimizer.Tests;

public sealed class MealPlanOptimizerTests
{
    private readonly MealPlanOptimizer _optimizer = new();

    [Fact]
    public void AssessmentData_FeedsTwelvePeople()
    {
        var result = _optimizer.Optimize(AssessmentData.Recipes, AssessmentData.Stock);

        Assert.Equal(12, result.MaxPeopleFed);
    }

    [Fact]
    public void AssessmentData_ReturnsEveryTiedCombination()
    {
        var result = _optimizer.Optimize(AssessmentData.Recipes, AssessmentData.Stock);

        // Worked out independently by brute force over every possible combination.
        var expected = new[]
        {
            "Burger x1, Pie x2, Pasta x1, Salad x1, Pizza x1",
            "Burger x1, Pie x1, Sandwich x1, Pasta x1, Salad x1, Pizza x1",
            "Pie x2, Sandwich x1, Pasta x1, Salad x1, Pizza x1",
            "Burger x2, Sandwich x2, Pizza x2",
            "Sandwich x2, Pasta x1, Pizza x2",
        };

        Assert.False(result.IsTruncated);
        Assert.Equal(
            expected.Order(StringComparer.Ordinal).ToArray(),
            result.Plans.Select(p => p.Signature).Order(StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void AssessmentData_PlansAreOrderedByLeastWaste()
    {
        var result = _optimizer.Optimize(AssessmentData.Recipes, AssessmentData.Stock);

        var expectedOrder = new[]
        {
            "Burger x1, Pie x2, Pasta x1, Salad x1, Pizza x1",              // 1 unit left over
            "Burger x1, Pie x1, Sandwich x1, Pasta x1, Salad x1, Pizza x1", // 3
            "Pie x2, Sandwich x1, Pasta x1, Salad x1, Pizza x1",            // 4
            "Burger x2, Sandwich x2, Pizza x2",                             // 5
            "Sandwich x2, Pasta x1, Pizza x2",                              // 9
        };

        Assert.Equal(expectedOrder, result.Plans.Select(p => p.Signature).ToArray());
        Assert.Equal(new[] { 1, 3, 4, 5, 9 }, result.Plans.Select(p => p.TotalLeftover).ToArray());
    }

    [Fact]
    public void EveryPlan_StaysWithinStock_AndAddsUp()
    {
        var recipes = AssessmentData.Recipes.ToDictionary(r => r.Name);
        var stock = AssessmentData.Stock;

        var result = _optimizer.Optimize(AssessmentData.Recipes, stock);

        foreach (var plan in result.Plans)
        {
            Assert.Equal(plan.PeopleFed, plan.Dishes.Sum(d => recipes[d.Key].Feeds * d.Value));

            foreach (var (ingredient, available) in stock)
            {
                var used = plan.Dishes.Sum(d => recipes[d.Key].Ingredients.GetValueOrDefault(ingredient) * d.Value);
                Assert.True(used <= available, $"{plan.Signature} uses {used} {ingredient} but only {available} exist.");
                Assert.Equal(available - used, plan.Leftovers[ingredient]);
            }
        }
    }

    [Fact]
    public void EmptyStock_FeedsNobody()
    {
        var empty = AssessmentData.Stock.ToDictionary(kv => kv.Key, _ => 0);

        var result = _optimizer.Optimize(AssessmentData.Recipes, empty);

        Assert.Equal(0, result.MaxPeopleFed);
        Assert.Empty(result.Plans);
    }

    [Fact]
    public void IngredientMissingFromStock_IsTreatedAsZero()
    {
        var recipes = new[] { Recipe("Toast", 1, ("Bread", 1)) };

        var result = _optimizer.Optimize(recipes, new Dictionary<string, int>());

        Assert.Equal(0, result.MaxPeopleFed);
    }

    [Fact]
    public void SingleRecipe_UsesTheScarcestIngredient()
    {
        var recipes = new[] { Recipe("Pizza", 4, ("Dough", 3), ("Cheese", 3)) };
        var stock = new Dictionary<string, int> { ["Dough"] = 10, ["Cheese"] = 7 };

        var result = _optimizer.Optimize(recipes, stock);

        var plan = Assert.Single(result.Plans);
        Assert.Equal(8, result.MaxPeopleFed);
        Assert.Equal(2, plan.Dishes["Pizza"]);
        Assert.Equal(4, plan.Leftovers["Dough"]);
        Assert.Equal(1, plan.Leftovers["Cheese"]);
    }

    [Fact]
    public void GreedyChoice_IsNotAlwaysBest()
    {
        // Greedy would take one Feast (feeds 5) and waste the rest; two Snacks (3 each) feed 6.
        var recipes = new[]
        {
            Recipe("Feast", 5, ("Rice", 4)),
            Recipe("Snack", 3, ("Rice", 3)),
        };
        var stock = new Dictionary<string, int> { ["Rice"] = 6 };

        var result = _optimizer.Optimize(recipes, stock);

        Assert.Equal(6, result.MaxPeopleFed);
        Assert.Equal("Snack x2", Assert.Single(result.Plans).Signature);
    }

    [Fact]
    public void MaxPlans_LimitsOutputAndFlagsTruncation()
    {
        var result = _optimizer.Optimize(AssessmentData.Recipes, AssessmentData.Stock, maxPlans: 2);

        Assert.Equal(12, result.MaxPeopleFed);
        Assert.Equal(2, result.Plans.Count);
        Assert.True(result.IsTruncated);
    }

    [Fact]
    public void NegativeStock_IsRejected()
    {
        var stock = new Dictionary<string, int> { ["Dough"] = -1 };

        Assert.Throws<ArgumentException>(() => _optimizer.Optimize(AssessmentData.Recipes, stock));
    }

    [Fact]
    public void RecipeWithoutIngredients_IsRejected()
    {
        var recipes = new[] { new RecipeDefinition("Air", 1, new Dictionary<string, int>()) };

        Assert.Throws<ArgumentException>(() => _optimizer.Optimize(recipes, AssessmentData.Stock));
    }

    [Fact]
    public void RecipeThatFeedsNobody_IsRejected()
    {
        var recipes = new[] { Recipe("Garnish", 0, ("Lettuce", 1)) };

        Assert.Throws<ArgumentException>(() => _optimizer.Optimize(recipes, AssessmentData.Stock));
    }

    private static RecipeDefinition Recipe(string name, int feeds, params (string Ingredient, int Quantity)[] ingredients) =>
        new(name, feeds, ingredients.ToDictionary(i => i.Ingredient, i => i.Quantity));
}
