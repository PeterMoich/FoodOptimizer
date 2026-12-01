using FoodOptimizer.Domain.Entities;

namespace FoodOptimizer.Application.Abstractions;

/// <summary>Read access to recipes and ingredients. Implemented in Infrastructure with EF Core.</summary>
public interface IFoodCatalog
{
    /// <summary>All recipes with their ingredient lines (and each line's ingredient) loaded.</summary>
    Task<IReadOnlyList<Recipe>> GetRecipesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Ingredient>> GetIngredientsAsync(CancellationToken cancellationToken = default);
}
