using FoodOptimizer.Application.Abstractions;
using FoodOptimizer.Application.Dtos;

namespace FoodOptimizer.Application.Services;

public interface ICatalogService
{
    Task<IReadOnlyList<RecipeDto>> GetRecipesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IngredientDto>> GetIngredientsAsync(CancellationToken cancellationToken = default);

    // Coming soon: recipe and ingredient management.
    // Task<RecipeDto> CreateRecipeAsync(UpsertRecipeRequest request, CancellationToken cancellationToken = default);
    // Task<RecipeDto> UpdateRecipeAsync(int id, UpsertRecipeRequest request, CancellationToken cancellationToken = default);
    // Task<IngredientDto> UpdateIngredientStockAsync(int id, int quantity, CancellationToken cancellationToken = default);
}

public sealed class CatalogService(IFoodCatalog catalog) : ICatalogService
{
    public async Task<IReadOnlyList<RecipeDto>> GetRecipesAsync(CancellationToken cancellationToken = default)
    {
        var recipes = await catalog.GetRecipesAsync(cancellationToken);

        return recipes
            .Select(r => new RecipeDto(
                r.Id,
                r.Name,
                r.Feeds,
                r.Icon,
                r.RecipeIngredients
                    .OrderBy(ri => ri.IngredientId)
                    .Select(ri => new RecipeIngredientDto(ri.IngredientId, ri.Ingredient.Name, ri.Quantity))
                    .ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<IngredientDto>> GetIngredientsAsync(CancellationToken cancellationToken = default)
    {
        var ingredients = await catalog.GetIngredientsAsync(cancellationToken);

        return ingredients
            .Select(i => new IngredientDto(i.Id, i.Name, i.QuantityAvailable))
            .ToList();
    }
}
