import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { InventoryItem, OptimizeResponse } from './models';

export const API = {
  recipes: '/api/recipes',
  ingredients: '/api/ingredients',
  optimize: '/api/optimize',
  login: '/api/auth/login',
  register: '/api/auth/register',
} as const;

@Injectable({ providedIn: 'root' })
export class FoodApi {
  private readonly http = inject(HttpClient);

  /** Runs the optimizer. Leave out inventory to use the stock stored in the database. */
  optimize(inventory?: InventoryItem[]): Observable<OptimizeResponse> {
    return this.http.post<OptimizeResponse>(API.optimize, { inventory: inventory ?? null });
  }
}
