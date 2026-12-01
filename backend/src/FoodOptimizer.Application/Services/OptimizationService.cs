using FoodOptimizer.Application.Abstractions;
using FoodOptimizer.Application.Common;
using FoodOptimizer.Application.Dtos;
using FoodOptimizer.Application.Optimization;

namespace FoodOptimizer.Application.Services;

public interface IOptimizationService
{
    Task<OptimizeResponse> OptimizeAsync(OptimizeRequest request, CancellationToken cancellationToken = default);
}

/// <summary>Loads the catalog, applies any "what if" stock, runs the optimizer and shapes the response.</summary>
public sealed class OptimizationService(IFoodCatalog catalog, IMealPlanOptimizer optimizer) : IOptimizationService
{
    /// <summary>Upper limit per ingredient for "what if" stock; keeps the search fast.</summary>
    public const int MaxQuantityPerIngredient = 500;

    public async Task<OptimizeResponse> OptimizeAsync(OptimizeRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var ingredients = await catalog.GetIngredientsAsync(cancellationToken);
        var recipes = await catalog.GetRecipesAsync(cancellationToken);

        var stockById = ingredients.ToDictionary(i => i.Id, i => i.QuantityAvailable);
        ApplyOverrides(stockById, request.Inventory);

        var nameById = ingredients.ToDictionary(i => i.Id, i => i.Name);
        var stockByName = stockById.ToDictionary(kv => nameById[kv.Key], kv => kv.Value, StringComparer.Ordinal);

        var definitions = recipes
            .Select(r => new RecipeDefinition(
                r.Name,
                r.Feeds,
                r.RecipeIngredients.ToDictionary(ri => ri.Ingredient.Name, ri => ri.Quantity, StringComparer.Ordinal)))
            .ToList();

        var result = optimizer.Optimize(definitions, stockByName);

        var recipeByName = recipes.ToDictionary(r => r.Name, StringComparer.Ordinal);

        var plans = result.Plans
            .Select((plan, index) => new MealPlanDto(
                Rank: index + 1,
                PeopleFed: plan.PeopleFed,
                TotalLeftover: plan.TotalLeftover,
                Dishes: plan.Dishes
                    .Select(d =>
                    {
                        var recipe = recipeByName[d.Key];
                        return new DishDto(recipe.Id, recipe.Name, recipe.Icon, d.Value, recipe.Feeds, d.Value * recipe.Feeds);
                    })
                    .ToList(),
                Ingredients: ingredients
                    .Select(ing =>
                    {
                        var available = stockByName[ing.Name];
                        var leftover = plan.Leftovers.GetValueOrDefault(ing.Name, available);
                        return new IngredientUsageDto(ing.Id, ing.Name, available, available - leftover, leftover);
                    })
                    .ToList()))
            .ToList();

        return new OptimizeResponse(result.MaxPeopleFed, plans.Count, result.IsTruncated, plans);
    }

    private static void ApplyOverrides(Dictionary<int, int> stockById, IReadOnlyList<InventoryItemDto>? overrides)
    {
        if (overrides is null)
        {
            return;
        }

        foreach (var item in overrides)
        {
            if (!stockById.ContainsKey(item.IngredientId))
            {
                throw new RequestValidationException($"Unknown ingredient id {item.IngredientId}.");
            }

            if (item.Quantity is < 0 or > MaxQuantityPerIngredient)
            {
                throw new RequestValidationException(
                    $"Quantity for ingredient {item.IngredientId} must be between 0 and {MaxQuantityPerIngredient}.");
            }

            stockById[item.IngredientId] = item.Quantity;
        }
    }
}
