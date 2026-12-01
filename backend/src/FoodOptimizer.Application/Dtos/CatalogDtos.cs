namespace FoodOptimizer.Application.Dtos;

public sealed record IngredientDto(int Id, string Name, int QuantityAvailable);

public sealed record RecipeIngredientDto(int IngredientId, string Name, int Quantity);

public sealed record RecipeDto(int Id, string Name, int Feeds, string Icon, IReadOnlyList<RecipeIngredientDto> Ingredients);
