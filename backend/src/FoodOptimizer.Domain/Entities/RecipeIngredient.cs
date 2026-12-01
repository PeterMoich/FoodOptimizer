namespace FoodOptimizer.Domain.Entities;

/// <summary>How many units of an ingredient one batch of a recipe needs.</summary>
public class RecipeIngredient
{
    public int RecipeId { get; set; }

    public Recipe Recipe { get; set; } = null!;

    public int IngredientId { get; set; }

    public Ingredient Ingredient { get; set; } = null!;

    public int Quantity { get; set; }
}
