const RECIPE_ICONS: Readonly<Record<string, string>> = {
  burger: '🍔',
  pie: '🥧',
  sandwich: '🥪',
  pasta: '🍝',
  salad: '🥗',
  pizza: '🍕',
};

const INGREDIENT_ICONS: Readonly<Record<string, string>> = {
  cucumber: '🥒',
  olives: '🫒',
  lettuce: '🥬',
  meat: '🥩',
  tomato: '🍅',
  cheese: '🧀',
  dough: '🍞',
};

export function recipeIcon(key: string): string {
  return RECIPE_ICONS[key.toLowerCase()] ?? '🍽️';
}

export function ingredientIcon(name: string): string {
  return INGREDIENT_ICONS[name.toLowerCase()] ?? '🧺';
}
