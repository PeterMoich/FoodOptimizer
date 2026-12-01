using FoodOptimizer.Application.Dtos;
using FoodOptimizer.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOptimizer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/recipes")]
public sealed class RecipesController(ICatalogService catalog) : ControllerBase
{
    /// <summary>All recipes with the ingredients each one needs.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RecipeDto>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<RecipeDto>> GetAll(CancellationToken cancellationToken) =>
        await catalog.GetRecipesAsync(cancellationToken);

    // ---------------------------------------------------------------------------------
    // Coming soon: recipe management. Recipes are currently seeded from the brief only.
    // ---------------------------------------------------------------------------------
    //
    // [HttpPost]
    // [ProducesResponseType<RecipeDto>(StatusCodes.Status201Created)]
    // public async Task<ActionResult<RecipeDto>> Create(UpsertRecipeRequest request, CancellationToken cancellationToken)
    // {
    //     var created = await catalog.CreateRecipeAsync(request, cancellationToken);
    //     return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    // }
    //
    // [HttpPut("{id:int}")]
    // public async Task<ActionResult<RecipeDto>> Update(int id, UpsertRecipeRequest request, CancellationToken cancellationToken) =>
    //     Ok(await catalog.UpdateRecipeAsync(id, request, cancellationToken));
}

[ApiController]
[Authorize]
[Route("api/ingredients")]
public sealed class IngredientsController(ICatalogService catalog) : ControllerBase
{
    /// <summary>All ingredients with the quantity currently in stock.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<IngredientDto>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<IngredientDto>> GetAll(CancellationToken cancellationToken) =>
        await catalog.GetIngredientsAsync(cancellationToken);

    // Coming soon: update stored stock levels.
    //
    // [HttpPut("{id:int}/stock")]
    // public async Task<ActionResult<IngredientDto>> UpdateStock(int id, [FromBody] int quantity, CancellationToken cancellationToken) =>
    //     Ok(await catalog.UpdateIngredientStockAsync(id, quantity, cancellationToken));
}
