using FoodOptimizer.Application.Abstractions;
using FoodOptimizer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOptimizer.Infrastructure.Persistence;

public sealed class FoodCatalog(AppDbContext db) : IFoodCatalog
{
    public async Task<IReadOnlyList<Recipe>> GetRecipesAsync(CancellationToken cancellationToken = default) =>
        await db.Recipes
            .AsNoTracking()
            .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .OrderBy(r => r.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Ingredient>> GetIngredientsAsync(CancellationToken cancellationToken = default) =>
        await db.Ingredients
            .AsNoTracking()
            .OrderBy(i => i.Id)
            .ToListAsync(cancellationToken);
}
