using System.ComponentModel.DataAnnotations;

namespace FoodOptimizer.Application.Dtos;

/// <summary>
/// Optional "what if" stock levels. Ingredients left out use the quantity stored in the database.
/// Nothing is saved; this only changes the calculation.
/// </summary>
public sealed record OptimizeRequest(IReadOnlyList<InventoryItemDto>? Inventory);

public sealed record InventoryItemDto(
    [Range(1, int.MaxValue)] int IngredientId,
    [Range(0, 500)] int Quantity);

public sealed record OptimizeResponse(
    int MaxPeopleFed,
    int PlanCount,
    bool IsTruncated,
    IReadOnlyList<MealPlanDto> Plans);

public sealed record MealPlanDto(
    int Rank,
    int PeopleFed,
    int TotalLeftover,
    IReadOnlyList<DishDto> Dishes,
    IReadOnlyList<IngredientUsageDto> Ingredients);

public sealed record DishDto(int RecipeId, string Name, string Icon, int Quantity, int FeedsEach, int PeopleFed);

public sealed record IngredientUsageDto(int IngredientId, string Name, int Available, int Used, int Leftover);
