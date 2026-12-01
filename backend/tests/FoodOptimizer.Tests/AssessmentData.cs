using FoodOptimizer.Application.Optimization;
using FoodOptimizer.Infrastructure.Persistence;

namespace FoodOptimizer.Tests;

/// <summary>Builds optimizer input straight from the seed data, so the tests also check the seed matches the brief.</summary>
internal static class AssessmentData
{
    public static IReadOnlyDictionary<string, int> Stock =>
        SeedData.Ingredients.ToDictionary(i => i.Name, i => i.QuantityAvailable);

    public static IReadOnlyList<RecipeDefinition> Recipes
    {
        get
        {
            var ingredientNames = SeedData.Ingredients.ToDictionary(i => i.Id, i => i.Name);
            var lines = SeedData.RecipeIngredients;

            return SeedData.Recipes
                .Select(r => new RecipeDefinition(
                    r.Name,
                    r.Feeds,
                    lines.Where(l => l.RecipeId == r.Id)
                         .ToDictionary(l => ingredientNames[l.IngredientId], l => l.Quantity)))
                .ToList();
        }
    }
}
