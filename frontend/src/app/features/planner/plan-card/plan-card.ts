import { Component, input } from '@angular/core';
import { IngredientUsage, MealPlan } from '../../../core/api/models';
import { recipeIcon } from '../../../shared/icons';

@Component({
  selector: 'app-plan-card',
  templateUrl: './plan-card.html',
  styleUrl: './plan-card.css',
})
export class PlanCard {
  readonly plan = input.required<MealPlan>();

  protected readonly icon = recipeIcon;

  protected percentUsed(usage: IngredientUsage): number {
    return usage.available === 0 ? 0 : Math.round((usage.used / usage.available) * 100);
  }
}
