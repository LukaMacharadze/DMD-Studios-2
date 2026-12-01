import {
  Component,
  OnInit,
  inject,
  signal,
  DestroyRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  Observable,
  forkJoin,
  finalize
} from 'rxjs';

import { InventoryService } from '../../../core/services/inventory.service';

import {
  Inventory as InventoryModel,
  InventoryMovement,
  InventoryMovementType,
  InventoryOperation
} from '../../../core/models/inventory.model';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './inventory.html',
  styleUrl: './inventory.scss'
})
export class Inventory implements OnInit {

  private readonly inventoryService = inject(InventoryService);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // State
  // ========================================

  readonly inventories = signal<InventoryModel[]>([]);
  readonly movements = signal<InventoryMovement[]>([]);

  readonly selectedInventory = signal<InventoryModel | null>(null);

  readonly loading = signal(false);
  readonly movementsLoading = signal(false);
  readonly saving = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  // ========================================
  // Statistics
  // ========================================

  readonly totalProducts = signal(0);
  readonly lowStockCount = signal(0);
  readonly outOfStockCount = signal(0);

  // ========================================
  // Inventory Pagination
  // ========================================

  readonly pageNumber = signal(1);
  readonly pageSize = 10;
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);

  // ========================================
  // Movement Pagination
  // ========================================

  readonly movementPageNumber = signal(1);
  readonly movementPageSize = 10;
  readonly movementTotalCount = signal(0);
  readonly movementTotalPages = signal(0);

  // ========================================
  // Filters
  // ========================================

  search = '';

  stockFilter: 'all' | 'low' | 'out' = 'all';

  movementFilter: InventoryMovementType | '' = '';

  movementProductId: number | null = null;

  readonly movementTypes: InventoryMovementType[] = [
    'StockIn',
    'StockOut',
    'Adjustment',
    'Return'
  ];

  // ========================================
  // Operation Form
  // ========================================

  operation: InventoryOperation = 'stock-in';

  quantity: number | null = 1;

  reason = '';

  readonly operations: {
    value: InventoryOperation;
    label: string;
  }[] = [
    {
      value: 'stock-in',
      label: 'Stock In'
    },
    {
      value: 'stock-out',
      label: 'Stock Out'
    },
    {
      value: 'adjustment',
      label: 'Adjustment'
    },
    {
      value: 'minimum-stock',
      label: 'Minimum Stock'
    }
  ];

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.refreshAll();

  }

  refreshAll(): void {

    this.error.set('');

    this.loadStatistics();
    this.loadInventories();
    this.loadMovements();

  }

  // ========================================
  // Statistics
  // ========================================

  loadStatistics(): void {

    forkJoin({

      all: this.inventoryService.getInventories({
        pageNumber: 1,
        pageSize: 1
      }),

      low: this.inventoryService.getInventories({
        pageNumber: 1,
        pageSize: 1,
        isLowStock: true
      }),

      out: this.inventoryService.getInventories({
        pageNumber: 1,
        pageSize: 1,
        isOutOfStock: true
      })

    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({

        next: result => {

          this.totalProducts.set(
            result.all.totalCount
          );

          this.lowStockCount.set(
            result.low.totalCount
          );

          this.outOfStockCount.set(
            result.out.totalCount
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Load Inventory
  // ========================================

  loadInventories(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);

    this.inventoryService.getInventories({

      pageNumber: this.pageNumber(),
      pageSize: this.pageSize,

      search: this.search.trim() || undefined,

      isLowStock:
        this.stockFilter === 'low'
          ? true
          : undefined,

      isOutOfStock:
        this.stockFilter === 'out'
          ? true
          : undefined,

      sortBy: 'name_asc'

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: result => {

          this.inventories.set(result.items);

          this.totalCount.set(result.totalCount);

          this.totalPages.set(result.totalPages);

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Inventory Filters
  // ========================================

  applyFilters(): void {

    if (this.loading() || this.saving()) {
      return;
    }

    this.error.set('');

    this.pageNumber.set(1);
    this.loadInventories();

  }

  resetFilters(): void {

    if (this.loading() || this.saving()) {
      return;
    }

    this.search = '';
    this.stockFilter = 'all';

    this.applyFilters();

  }

  // ========================================
  // Inventory Pagination
  // ========================================

  previousPage(): void {

    if (
      this.pageNumber() <= 1 ||
      this.loading() ||
      this.saving()
    ) {
      return;
    }

    this.pageNumber.update(page => page - 1);

    this.loadInventories();

  }

  nextPage(): void {

    if (
      this.pageNumber() >= this.totalPages() ||
      this.loading() ||
      this.saving()
    ) {
      return;
    }

    this.pageNumber.update(page => page + 1);

    this.loadInventories();

  }

  // ========================================
  // Select Product
  // ========================================

  selectInventory(item: InventoryModel): void {

    if (this.saving()) {
      return;
    }

    this.selectedInventory.set(item);

    this.operation = 'stock-in';

    this.quantity = 1;
    this.reason = '';

    this.error.set('');
    this.success.set('');

  }

  closeOperation(): void {

    if (this.saving()) {
      return;
    }

    this.selectedInventory.set(null);

    this.quantity = 1;
    this.reason = '';

  }

  // ========================================
  // Change Operation
  // ========================================

  changeOperation(operation: InventoryOperation): void {

    if (this.saving()) {
      return;
    }

    this.operation = operation;

    this.reason = '';

    this.error.set('');

    const item = this.selectedInventory();

    if (!item) {
      return;
    }

    switch (operation) {

      case 'stock-in':
      case 'stock-out':

        this.quantity = 1;
        break;

      case 'adjustment':

        this.quantity = item.quantity;
        break;

      case 'minimum-stock':

        this.quantity = item.minimumStock;
        break;

    }

  }

  getQuantityLabel(): string {

    switch (this.operation) {

      case 'adjustment':
        return 'New quantity';

      case 'minimum-stock':
        return 'Minimum stock';

      default:
        return 'Quantity';

    }

  }

  // ========================================
  // Save Operation
  // ========================================

  saveOperation(): void {

    const item = this.selectedInventory();

    if (
      !item ||
      this.saving() ||
      this.loading() ||
      this.movementsLoading()
    ) {
      return;
    }

    this.error.set('');
    this.success.set('');

    const quantity = this.quantity;

    const reason = this.reason.trim();

    if (
      quantity === null ||
      !Number.isInteger(quantity) ||
      quantity < 0
    ) {

      this.error.set(
        'Enter a valid non-negative whole number.'
      );

      return;

    }

    if (
      (
        this.operation === 'stock-in' ||
        this.operation === 'stock-out'
      ) &&
      quantity <= 0
    ) {

      this.error.set(
        'Quantity must be greater than zero.'
      );

      return;

    }

    if (
      this.operation === 'stock-out' &&
      quantity > item.quantity
    ) {

      this.error.set(
        'Not enough stock available.'
      );

      return;

    }

    if (
      this.operation === 'adjustment' &&
      !reason
    ) {

      this.error.set(
        'A reason is required for stock adjustment.'
      );

      return;

    }

    if (
      this.operation === 'adjustment' &&
      quantity === item.quantity
    ) {

      this.error.set(
        'New quantity must differ from current quantity.'
      );

      return;

    }

    if (
      this.operation === 'minimum-stock' &&
      quantity === item.minimumStock
    ) {

      this.error.set(
        'Minimum stock has not changed.'
      );

      return;

    }

    const operationLabel = this.operations.find(
      operation => operation.value === this.operation
    )?.label ?? this.operation;

    if (
      !confirm(
        `Apply ${operationLabel} to "${item.productName}"?`
      )
    ) {
      return;
    }

    let request: Observable<InventoryModel>;

    switch (this.operation) {

      case 'stock-in':

        request = this.inventoryService.stockIn(
          item.productId,
          {
            quantity,
            reason: reason || null
          }
        );

        break;

      case 'stock-out':

        request = this.inventoryService.stockOut(
          item.productId,
          {
            quantity,
            reason: reason || null
          }
        );

        break;

      case 'adjustment':

        request = this.inventoryService.adjustStock(
          item.productId,
          {
            newQuantity: quantity,
            reason
          }
        );

        break;

      case 'minimum-stock':

        request = this.inventoryService.updateMinimumStock(
          item.productId,
          {
            minimumStock: quantity
          }
        );

        break;

    }

    this.saving.set(true);

    request
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: () => {

          this.selectedInventory.set(null);

          this.quantity = 1;
          this.reason = '';

          this.movementPageNumber.set(1);

          this.refreshAll();

          this.success.set(
            `${operationLabel} completed successfully.`
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Inventory Movements
  // ========================================

  loadMovements(): void {

    if (this.movementsLoading()) {
      return;
    }

    this.movementsLoading.set(true);

    this.inventoryService.getMovements({

      pageNumber: this.movementPageNumber(),
      pageSize: this.movementPageSize,

      productId: this.movementProductId ?? undefined,

      movementType: this.movementFilter || undefined,

      sortBy: 'newest'

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.movementsLoading.set(false))
      )
      .subscribe({

        next: result => {

          this.movements.set(result.items);

          this.movementTotalCount.set(
            result.totalCount
          );

          this.movementTotalPages.set(
            result.totalPages
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  viewProductMovements(item: InventoryModel): void {

    if (this.movementsLoading() || this.saving()) {
      return;
    }

    this.movementProductId = item.productId;

    this.movementFilter = '';

    this.applyMovementFilters();

  }

  applyMovementFilters(): void {

    if (this.movementsLoading() || this.saving()) {
      return;
    }

    this.error.set('');

    this.movementPageNumber.set(1);

    this.loadMovements();

  }

  resetMovementFilters(): void {

    if (this.movementsLoading() || this.saving()) {
      return;
    }

    this.movementProductId = null;

    this.movementFilter = '';

    this.applyMovementFilters();

  }

  // ========================================
  // Movement Pagination
  // ========================================

  previousMovementPage(): void {

    if (
      this.movementPageNumber() <= 1 ||
      this.movementsLoading() ||
      this.saving()
    ) {
      return;
    }

    this.movementPageNumber.update(
      page => page - 1
    );

    this.loadMovements();

  }

  nextMovementPage(): void {

    if (
      this.movementPageNumber() >= this.movementTotalPages() ||
      this.movementsLoading() ||
      this.saving()
    ) {
      return;
    }

    this.movementPageNumber.update(
      page => page + 1
    );

    this.loadMovements();

  }

  // ========================================
  // Helpers
  // ========================================

  getStockStatus(item: InventoryModel): string {

    if (item.isOutOfStock) {
      return 'Out of stock';
    }

    if (item.isLowStock) {
      return 'Low stock';
    }

    return 'In stock';

  }

  getStockClass(item: InventoryModel): string {

    if (item.isOutOfStock) {
      return 'status-out';
    }

    if (item.isLowStock) {
      return 'status-low';
    }

    return 'status-in';

  }

  getMovementLabel(type: InventoryMovementType): string {

    switch (type) {

      case 'StockIn':
        return 'Stock In';

      case 'StockOut':
        return 'Stock Out';

      case 'Adjustment':
        return 'Adjustment';

      case 'Return':
        return 'Return';

      default:
        return type;

    }

  }

  getMovementChange(movement: InventoryMovement): number {

    return movement.newQuantity -
      movement.previousQuantity;

  }

  private getErrorMessage(err: any): string {

    const validationErrors = err?.error?.errors;

    if (validationErrors) {

      return Object.values(validationErrors)
        .flat()
        .join(' ');

    }

    if (typeof err?.error === 'string') {

      return err.error;

    }

    return err?.error?.detail
      || err?.error?.message
      || err?.error?.title
      || 'Something went wrong. Please try again.';

  }

}