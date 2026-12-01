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
import { finalize } from 'rxjs';

import { OrderService } from '../../../core/services/order.service';

import {
  Order,
  OrderStatus
} from '../../../core/models/order.model';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './orders.html',
  styleUrl: './orders.scss'
})
export class Orders implements OnInit {

  private readonly orderService = inject(OrderService);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // State
  // ========================================

  readonly orders = signal<Order[]>([]);
  readonly selectedOrder = signal<Order | null>(null);

  readonly loading = signal(false);
  readonly detailsLoading = signal(false);
  readonly saving = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly pageNumber = signal(1);
  readonly pageSize = 10;

  readonly totalCount = signal(0);
  readonly totalPages = signal(0);

  readonly statuses: OrderStatus[] = [
    'Pending',
    'Paid',
    'Processing',
    'Shipped',
    'Delivered',
    'Cancelled'
  ];

  search = '';
  statusFilter: OrderStatus | '' = '';

  newStatus: OrderStatus = 'Pending';
  statusComment = '';

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadOrders();

  }

  // ========================================
  // Load Orders
  // ========================================

  loadOrders(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.orderService.getAdminOrders({

      pageNumber: this.pageNumber(),
      pageSize: this.pageSize,

      search: this.search.trim() || undefined,
      status: this.statusFilter || undefined,

      sortBy: 'newest'

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: result => {

          this.orders.set(result.items);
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
  // Filters
  // ========================================

  applyFilters(): void {

    if (this.loading()) {
      return;
    }

    this.pageNumber.set(1);
    this.loadOrders();

  }

  resetFilters(): void {

    if (this.loading()) {
      return;
    }

    this.search = '';
    this.statusFilter = '';

    this.pageNumber.set(1);
    this.loadOrders();

  }

  // ========================================
  // Pagination
  // ========================================

  previousPage(): void {

    if (
      this.pageNumber() <= 1 ||
      this.loading()
    ) {
      return;
    }

    this.pageNumber.update(page => page - 1);
    this.loadOrders();

  }

  nextPage(): void {

    if (
      this.pageNumber() >= this.totalPages() ||
      this.loading()
    ) {
      return;
    }

    this.pageNumber.update(page => page + 1);
    this.loadOrders();

  }

  // ========================================
  // Order Details
  // ========================================

  viewOrder(orderId: number): void {

    if (
      this.detailsLoading() ||
      this.saving()
    ) {
      return;
    }

    this.detailsLoading.set(true);

    this.error.set('');
    this.success.set('');

    this.selectedOrder.set(null);

    this.orderService.getAdminOrderById(orderId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.detailsLoading.set(false))
      )
      .subscribe({

        next: order => {

          this.selectedOrder.set(order);

          this.newStatus = order.status;
          this.statusComment = '';

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  closeDetails(): void {

    if (this.saving()) {
      return;
    }

    this.selectedOrder.set(null);
    this.statusComment = '';

  }

  // ========================================
  // Update Status
  // ========================================

  updateStatus(): void {

    const order = this.selectedOrder();

    if (!order || this.saving()) {
      return;
    }

    this.error.set('');
    this.success.set('');

    if (order.status === this.newStatus) {

      this.error.set('Select a different status.');
      return;

    }

    if (
      !confirm(
        `Change order ${order.orderNumber} status ` +
        `from ${order.status} to ${this.newStatus}?`
      )
    ) {
      return;
    }

    this.saving.set(true);

    this.orderService.updateOrderStatus(
      order.id,
      {
        status: this.newStatus,
        comment: this.statusComment.trim() || null
      }
    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: () => {

          this.statusComment = '';

          this.refreshSelectedOrder(order.id);

          this.loadOrders();

          this.success.set(
            'Order status updated successfully.'
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  private refreshSelectedOrder(orderId: number): void {

    this.detailsLoading.set(true);

    this.orderService.getAdminOrderById(orderId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.detailsLoading.set(false))
      )
      .subscribe({

        next: order => {

          if (this.selectedOrder()?.id !== orderId) {
            return;
          }

          this.selectedOrder.set(order);
          this.newStatus = order.status;

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Helpers
  // ========================================

  getStatusClass(status: string): string {

    return `status-${status.toLowerCase()}`;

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