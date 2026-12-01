namespace FoodOptimizer.Domain.Entities;

/// <summary>An ingredient and how many units are currently in stock.</summary>
public class Ingredient
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int QuantityAvailable { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
