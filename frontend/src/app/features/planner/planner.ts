import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, linkedSignal, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { API, FoodApi } from '../../core/api/food-api';
import { describeHttpError } from '../../core/api/http-errors';
import { Ingredient, OptimizeResponse, Recipe, StockItem } from '../../core/api/models';
import { InventoryPanel, MAX_QUANTITY, QuantityChange } from './inventory-panel/inventory-panel';
import { PlanCard } from './plan-card/plan-card';
import { RecipeCard } from './recipe-card/recipe-card';

@Component({
  selector: 'app-planner',
  imports: [InventoryPanel, PlanCard, RecipeCard],
  templateUrl: './planner.html',
  styleUrl: './planner.css',
})
export class Planner {
  private readonly api = inject(FoodApi);
  private readonly destroyRef = inject(DestroyRef);

  // Data loaded as signals with the stable httpResource API.
  protected readonly recipes = httpResource<Recipe[]>(() => API.recipes, { defaultValue: [] });
  protected readonly ingredients = httpResource<Ingredient[]>(() => API.ingredients, { defaultValue: [] });

  protected readonly recipeList = computed(() => (this.recipes.hasValue() ? this.recipes.value() : []));

  /** "What if" stock. Resets automatically whenever the ingredients are (re)loaded. */
  protected readonly stock = linkedSignal<StockItem[]>(() =>
    (this.ingredients.hasValue() ? this.ingredients.value() : []).map((i) => ({ ...i, quantity: i.quantityAvailable })),
  );

  protected readonly isModified = computed(() => this.stock().some((i) => i.quantity !== i.quantityAvailable));

  protected readonly result = signal<OptimizeResponse | null>(null);
  protected readonly optimizing = signal(false);
  protected readonly error = signal<string | null>(null);

  /** Which stock changes the current result was calculated with. */
  private readonly lastRunKey = signal<string | null>(null);

  /** True when the stock has changed since the last run, so the result may be out of date. */
  protected readonly isStale = computed(
    () => this.result() !== null && this.lastRunKey() !== changesKey(this.stock()),
  );

  protected readonly loadError = computed(() => {
    const failure = this.recipes.error() ?? this.ingredients.error();
    return failure ? describeHttpError(failure) : null;
  });

  constructor() {
    this.optimize();
  }

  protected optimize(): void {
    const items = this.stock();
    const inventory = this.isModified()
      ? items.map((i) => ({ ingredientId: i.id, quantity: i.quantity }))
      : undefined;
    const key = changesKey(items);

    this.optimizing.set(true);
    this.error.set(null);

    this.api
      .optimize(inventory)
      .pipe(
        finalize(() => this.optimizing.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (response) => {
          this.result.set(response);
          this.lastRunKey.set(key);
        },
        error: (err: unknown) => this.error.set(describeHttpError(err)),
      });
  }

  protected setQuantity(change: QuantityChange): void {
    const quantity = Math.min(MAX_QUANTITY, Math.max(0, change.quantity));
    this.stock.update((items) => items.map((i) => (i.id === change.id ? { ...i, quantity } : i)));
  }

  protected resetStock(): void {
    this.stock.update((items) => items.map((i) => ({ ...i, quantity: i.quantityAvailable })));
  }
}

/** A key built only from the changed quantities, so "no changes" is the same before and after loading. */
function changesKey(items: StockItem[]): string {
  return items
    .filter((i) => i.quantity !== i.quantityAvailable)
    .map((i) => `${i.id}:${i.quantity}`)
    .join('|');
}
