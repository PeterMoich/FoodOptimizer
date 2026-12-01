import { Component } from '@angular/core';
// import { HttpClient } from '@angular/common/http';
// import { inject, signal } from '@angular/core';
// import { FormArray, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
// import { API } from '../../core/api/food-api';
// import { Recipe } from '../../core/api/models';

/**
 * Recipe and ingredient management: COMING SOON.
 *
 * For now the recipes and stock are seeded once from the assessment brief (see SeedData.cs).
 * The planned implementation is kept below, commented out, together with the matching
 * API endpoints in RecipesController and IngredientsController.
 */
@Component({
  selector: 'app-manage',
  templateUrl: './manage.html',
  styleUrl: './manage.css',
})
export class Manage {
  protected readonly plannedFeatures = [
    'Add new recipes with their ingredients and how many people they feed',
    'Edit or remove existing recipes',
    'Add ingredients and update the stock that is saved in the database',
  ];

  // --------------------------------------------------------------------------
  // Coming soon: uncomment together with the API endpoints.
  // --------------------------------------------------------------------------
  //
  // private readonly fb = inject(NonNullableFormBuilder);
  // private readonly http = inject(HttpClient);
  //
  // protected readonly saving = signal(false);
  // protected readonly editingId = signal<number | null>(null);
  //
  // protected readonly recipeForm = this.fb.group({
  //   name: ['', [Validators.required, Validators.maxLength(100)]],
  //   feeds: [1, [Validators.required, Validators.min(1)]],
  //   icon: ['', [Validators.required]],
  //   ingredients: this.fb.array([this.ingredientLine()]),
  // });
  //
  // protected get ingredientLines(): FormArray {
  //   return this.recipeForm.controls.ingredients;
  // }
  //
  // protected addLine(): void {
  //   this.ingredientLines.push(this.ingredientLine());
  // }
  //
  // protected removeLine(index: number): void {
  //   this.ingredientLines.removeAt(index);
  // }
  //
  // protected edit(recipe: Recipe): void {
  //   this.editingId.set(recipe.id);
  //   this.recipeForm.patchValue({ name: recipe.name, feeds: recipe.feeds, icon: recipe.icon });
  //   this.ingredientLines.clear();
  //   recipe.ingredients.forEach((line) =>
  //     this.ingredientLines.push(this.ingredientLine(line.ingredientId, line.quantity)),
  //   );
  // }
  //
  // protected save(): void {
  //   if (this.recipeForm.invalid) {
  //     this.recipeForm.markAllAsTouched();
  //     return;
  //   }
  //   const id = this.editingId();
  //   const body = this.recipeForm.getRawValue();
  //   const request$ = id === null
  //     ? this.http.post<Recipe>(API.recipes, body)
  //     : this.http.put<Recipe>(`${API.recipes}/${id}`, body);
  //   this.saving.set(true);
  //   request$.subscribe({
  //     next: () => { this.saving.set(false); this.recipeForm.reset(); this.editingId.set(null); },
  //     error: () => this.saving.set(false),
  //   });
  // }
  //
  // private ingredientLine(ingredientId = 0, quantity = 1) {
  //   return this.fb.group({
  //     ingredientId: [ingredientId, [Validators.required, Validators.min(1)]],
  //     quantity: [quantity, [Validators.required, Validators.min(1)]],
  //   });
  // }
}
