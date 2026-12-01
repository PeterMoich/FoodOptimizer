import { Component, input } from '@angular/core';
import { Recipe } from '../../../core/api/models';
import { recipeIcon } from '../../../shared/icons';

@Component({
  selector: 'app-recipe-card',
  template: `
    <article class="card">
      <div class="head">
        <span class="emoji" aria-hidden="true">{{ icon(recipe().icon) }}</span>
        <div>
          <h3>{{ recipe().name }}</h3>
          <span class="feeds">Feeds {{ recipe().feeds }}</span>
        </div>
      </div>
      <ul>
        @for (line of recipe().ingredients; track line.ingredientId) {
          <li>{{ line.quantity }} × {{ line.name }}</li>
        }
      </ul>
    </article>
  `,
  styles: `
    .card { padding: 14px 16px; height: 100%; }
    .head { display: flex; align-items: center; gap: 10px; margin-bottom: 8px; }
    .emoji { font-size: 1.8rem; }
    .feeds { font-size: 0.8rem; font-weight: 700; color: var(--primary); }
    ul { margin: 0; padding-left: 18px; color: var(--muted); font-size: 0.88rem; }
  `,
})
export class RecipeCard {
  readonly recipe = input.required<Recipe>();

  protected readonly icon = recipeIcon;
}
