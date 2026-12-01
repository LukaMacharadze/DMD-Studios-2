
import {
  Component,
  OnInit,
  inject,
  signal,
  DestroyRef
} from '@angular/core';

import { RouterLink } from '@angular/router';
import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  LucideAngularModule,
  Package,
  ShoppingBag,
  ArrowRight,
  ChevronLeft,
  ChevronRight,
  RefreshCw,
  AlertCircle
} from 'lucide-angular';

import { OrderService } from '../../../core/services/order.service';
import { Order } from '../../../core/models/order.model';
import { PagedResult } from '../../../core/models/paged-result.model';

@Component({
  selector: 'app-my-orders',
  standalone: true,
  imports: [
    RouterLink,
    DatePipe,
    DecimalPipe,
    LucideAngularModule
  ],
  templateUrl: './my-orders.html',
  styleUrl: './my-orders.scss'
})
export class MyOrders implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly orderService = inject(OrderService);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Icons
  // ========================================

  readonly PackageIcon = Package;
  readonly ShoppingBagIcon = ShoppingBag;
  readonly ArrowRightIcon = ArrowRight;
  readonly ChevronLeftIcon = ChevronLeft;
  readonly ChevronRightIcon = ChevronRight;
  readonly RefreshIcon = RefreshCw;
  readonly AlertCircleIcon = AlertCircle;

  // ========================================
  // State
  // ========================================

  readonly result = signal<PagedResult<Order> | null>(null);

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly pageNumber = signal(1);
  readonly pageSize = 6;

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadOrders();

  }

  // ========================================
  // Load Orders
  // ========================================

  loadOrders(page: number = this.pageNumber()): void {

    if (this.isLoading() || page < 1) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.orderService
      .getMyOrders(page, this.pageSize)
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() => {
          this.isLoading.set(false);
        })

      )
      .subscribe({

        next: result => {

          this.result.set(result);
          this.pageNumber.set(result.pageNumber);

        },

        error: (error: HttpErrorResponse) => {

          this.handleError(error);

        }

      });

  }

  // ========================================
  // Pagination
  // ========================================

  previousPage(): void {

    if (this.result()?.hasPreviousPage) {

      this.loadOrders(this.pageNumber() - 1);

    }

  }

  nextPage(): void {

    if (this.result()?.hasNextPage) {

      this.loadOrders(this.pageNumber() + 1);

    }

  }

  // ========================================
  // Status Helpers
  // ========================================

  getStatusClass(status: string): string {

    switch (status) {

      case 'Paid':
      case 'Delivered':
        return 'status-success';

      case 'Pending':
        return 'status-pending';

      case 'Processing':
      case 'Shipped':
        return 'status-progress';

      case 'Cancelled':
        return 'status-danger';

      default:
        return 'status-neutral';

    }

  }

  formatStatus(status: string): string {

    return status.replace(/([a-z])([A-Z])/g, '$1 $2');

  }

  // ========================================
  // Error Handling
  // ========================================

  private handleError(error: HttpErrorResponse): void {

    switch (error.status) {

      case 0:

        this.errorMessage.set(
          'Unable to connect to the server.'
        );

        break;

      case 401:

        this.errorMessage.set(
          'Please sign in to view your orders.'
        );

        break;

      case 403:

        this.errorMessage.set(
          'You do not have access to this resource.'
        );

        break;

      default:

        this.errorMessage.set(
          'Unable to load your orders. Please try again.'
        );

    }

  }

}
