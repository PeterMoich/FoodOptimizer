import { Component, input, output } from '@angular/core';
import { StockItem } from '../../../core/api/models';
import { ingredientIcon } from '../../../shared/icons';

/** Matches OptimizationService.MaxQuantityPerIngredient on the API. */
export const MAX_QUANTITY = 500;

export interface QuantityChange {
  id: number;
  quantity: number;
}

@Component({
  selector: 'app-inventory-panel',
  templateUrl: './inventory-panel.html',
  styleUrl: './inventory-panel.css',
})
export class InventoryPanel {
  readonly items = input.required<StockItem[]>();
  readonly modified = input(false);
  readonly loading = input(false);

  readonly quantityChange = output<QuantityChange>();
  readonly resetAll = output<void>();

  protected readonly max = MAX_QUANTITY;
  protected readonly icon = ingredientIcon;

  protected step(item: StockItem, delta: number): void {
    this.quantityChange.emit({ id: item.id, quantity: item.quantity + delta });
  }

  protected typed(item: StockItem, event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = Math.trunc(Number(input.value));
    const quantity = Number.isFinite(value) ? value : 0;
    this.quantityChange.emit({ id: item.id, quantity });
    // Show the clamped value if the user typed something out of range.
    input.value = String(Math.min(MAX_QUANTITY, Math.max(0, quantity)));
  }
}
