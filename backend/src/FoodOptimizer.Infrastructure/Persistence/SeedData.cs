using FoodOptimizer.Domain.Entities;

namespace FoodOptimizer.Infrastructure.Persistence;

/// <summary>
/// The recipes and stock from the assessment brief. Seeded once through EF Core <c>HasData</c>,
/// so they are part of the initial migration.
/// </summary>
public static class SeedData
{
    public static class IngredientIds
    {
        public const int Cucumber = 1;
        public const int Olives = 2;
        public const int Lettuce = 3;
        public const int Meat = 4;
        public const int Tomato = 5;
        public const int Cheese = 6;
        public const int Dough = 7;
    }

    public static class RecipeIds
    {
        public const int Burger = 1;
        public const int Pie = 2;
        public const int Sandwich = 3;
        public const int Pasta = 4;
        public const int Salad = 5;
        public const int Pizza = 6;
    }

    public static Ingredient[] Ingredients =>
    [
        new() { Id = IngredientIds.Cucumber, Name = "Cucumber", QuantityAvailable = 2 },
        new() { Id = IngredientIds.Olives, Name = "Olives", QuantityAvailable = 2 },
        new() { Id = IngredientIds.Lettuce, Name = "Lettuce", QuantityAvailable = 3 },
        new() { Id = IngredientIds.Meat, Name = "Meat", QuantityAvailable = 6 },
        new() { Id = IngredientIds.Tomato, Name = "Tomato", QuantityAvailable = 6 },
        new() { Id = IngredientIds.Cheese, Name = "Cheese", QuantityAvailable = 8 },
        new() { Id = IngredientIds.Dough, Name = "Dough", QuantityAvailable = 10 },
    ];

    public static Recipe[] Recipes =>
    [
        new() { Id = RecipeIds.Burger, Name = "Burger", Feeds = 1, Icon = "burger" },
        new() { Id = RecipeIds.Pie, Name = "Pie", Feeds = 1, Icon = "pie" },
        new() { Id = RecipeIds.Sandwich, Name = "Sandwich", Feeds = 1, Icon = "sandwich" },
        new() { Id = RecipeIds.Pasta, Name = "Pasta", Feeds = 2, Icon = "pasta" },
        new() { Id = RecipeIds.Salad, Name = "Salad", Feeds = 3, Icon = "salad" },
        new() { Id = RecipeIds.Pizza, Name = "Pizza", Feeds = 4, Icon = "pizza" },
    ];

    public static RecipeIngredient[] RecipeIngredients =>
    [
        // Burger: 1 Meat, 1 Lettuce, 1 Tomato, 1 Cheese, 1 Dough
        Line(RecipeIds.Burger, IngredientIds.Meat, 1),
        Line(RecipeIds.Burger, IngredientIds.Lettuce, 1),
        Line(RecipeIds.Burger, IngredientIds.Tomato, 1),
        Line(RecipeIds.Burger, IngredientIds.Cheese, 1),
        Line(RecipeIds.Burger, IngredientIds.Dough, 1),

        // Pie: 2 Dough, 2 Meat
        Line(RecipeIds.Pie, IngredientIds.Dough, 2),
        Line(RecipeIds.Pie, IngredientIds.Meat, 2),

        // Sandwich: 1 Dough, 1 Cucumber
        Line(RecipeIds.Sandwich, IngredientIds.Dough, 1),
        Line(RecipeIds.Sandwich, IngredientIds.Cucumber, 1),

        // Pasta: 2 Dough, 1 Tomato, 2 Cheese, 1 Meat
        Line(RecipeIds.Pasta, IngredientIds.Dough, 2),
        Line(RecipeIds.Pasta, IngredientIds.Tomato, 1),
        Line(RecipeIds.Pasta, IngredientIds.Cheese, 2),
        Line(RecipeIds.Pasta, IngredientIds.Meat, 1),

        // Salad: 2 Lettuce, 2 Tomato, 1 Cucumber, 2 Cheese, 1 Olives
        Line(RecipeIds.Salad, IngredientIds.Lettuce, 2),
        Line(RecipeIds.Salad, IngredientIds.Tomato, 2),
        Line(RecipeIds.Salad, IngredientIds.Cucumber, 1),
        Line(RecipeIds.Salad, IngredientIds.Cheese, 2),
        Line(RecipeIds.Salad, IngredientIds.Olives, 1),

        // Pizza: 3 Dough, 2 Tomato, 3 Cheese, 1 Olives
        Line(RecipeIds.Pizza, IngredientIds.Dough, 3),
        Line(RecipeIds.Pizza, IngredientIds.Tomato, 2),
        Line(RecipeIds.Pizza, IngredientIds.Cheese, 3),
        Line(RecipeIds.Pizza, IngredientIds.Olives, 1),
    ];

    private static RecipeIngredient Line(int recipeId, int ingredientId, int quantity) =>
        new() { RecipeId = recipeId, IngredientId = ingredientId, Quantity = quantity };
}
