// Shapes returned by the FoodOptimizer API (camelCase JSON).

export interface RecipeIngredient {
  ingredientId: number;
  name: string;
  quantity: number;
}

export interface Recipe {
  id: number;
  name: string;
  feeds: number;
  icon: string;
  ingredients: RecipeIngredient[];
}

export interface Ingredient {
  id: number;
  name: string;
  quantityAvailable: number;
}

export interface InventoryItem {
  ingredientId: number;
  quantity: number;
}

export interface Dish {
  recipeId: number;
  name: string;
  icon: string;
  quantity: number;
  feedsEach: number;
  peopleFed: number;
}

export interface IngredientUsage {
  ingredientId: number;
  name: string;
  available: number;
  used: number;
  leftover: number;
}

export interface MealPlan {
  rank: number;
  peopleFed: number;
  totalLeftover: number;
  dishes: Dish[];
  ingredients: IngredientUsage[];
}

export interface OptimizeResponse {
  maxPeopleFed: number;
  planCount: number;
  isTruncated: boolean;
  plans: MealPlan[];
}

export interface AuthResponse {
  token: string;
  username: string;
  expiresAtUtc: string;
}

/** An ingredient on the planner, with the "what if" quantity the user has set. */
export interface StockItem extends Ingredient {
  quantity: number;
}
