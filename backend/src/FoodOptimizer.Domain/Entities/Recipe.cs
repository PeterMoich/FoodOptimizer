namespace FoodOptimizer.Domain.Entities;

/// <summary>A dish that can be made from ingredients and feeds a fixed number of people.</summary>
public class Recipe
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Number of people one batch of this recipe feeds.</summary>
    public int Feeds { get; set; }

    /// <summary>Icon key used by the UI (e.g. "pizza").</summary>
    public string Icon { get; set; } = string.Empty;

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
