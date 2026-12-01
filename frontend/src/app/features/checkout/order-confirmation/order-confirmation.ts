
import {
  Component,
  OnInit,
  inject,
  signal,
  DestroyRef
} from '@angular/core';

import {
  ActivatedRoute,
  RouterLink
} from '@angular/router';

import {
  DatePipe,
  DecimalPipe
} from '@angular/common';

import {
  HttpErrorResponse
} from '@angular/common/http';

import {
  forkJoin,
  of,
  catchError,
  finalize
} from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  LucideAngularModule,
  CheckCircle,
  ShoppingBag,
  ArrowRight,
  ArrowLeft,
  Truck,
  MapPin,
  CreditCard,
  UserRound,
  Package,
  RefreshCw,
  AlertCircle,
  Clock,
  ShieldCheck
} from 'lucide-angular';

import {
  OrderService
} from '../../../core/services/order.service';

import {
  PaymentService
} from '../../../core/services/payment.service';

import {
  Order
} from '../../../core/models/order.model';

import {
  Payment
} from '../../../core/models/payment.model';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [
    RouterLink,
    DatePipe,
    DecimalPipe,
    LucideAngularModule
  ],
  templateUrl: './order-confirmation.html',
  styleUrl: './order-confirmation.scss'
})
export class OrderConfirmation implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly route = inject(ActivatedRoute);

  private readonly orderService = inject(OrderService);

  private readonly paymentService = inject(PaymentService);

  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Icons
  // ========================================

  readonly CheckCircleIcon = CheckCircle;
  readonly ShoppingBagIcon = ShoppingBag;
  readonly ArrowRightIcon = ArrowRight;
  readonly ArrowLeftIcon = ArrowLeft;
  readonly TruckIcon = Truck;
  readonly MapPinIcon = MapPin;
  readonly CreditCardIcon = CreditCard;
  readonly UserIcon = UserRound;
  readonly PackageIcon = Package;
  readonly RefreshIcon = RefreshCw;
  readonly AlertCircleIcon = AlertCircle;
  readonly ClockIcon = Clock;
  readonly ShieldCheckIcon = ShieldCheck;

  // ========================================
  // State
  // ========================================

  readonly order = signal<Order | null>(null);

  readonly payment = signal<Payment | null>(null);

  readonly isLoading = signal(true);

  readonly errorMessage = signal<string | null>(null);

  readonly paymentError = signal<string | null>(null);

  private orderId = 0;

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    const orderId = Number(
      this.route.snapshot.paramMap.get('orderId')
      ?? this.route.snapshot.paramMap.get('id')
    );

    if (
      !Number.isSafeInteger(orderId) ||
      orderId <= 0
    ) {

      this.errorMessage.set(
        'Invalid order reference.'
      );

      this.isLoading.set(false);

      return;

    }

    this.orderId = orderId;

    this.loadOrder();

  }

  // ========================================
  // Load Order and Payment
  // ========================================

  loadOrder(): void {

    if (this.orderId <= 0) {
      return;
    }

    this.isLoading.set(true);

    this.errorMessage.set(null);
    this.paymentError.set(null);

    this.order.set(null);
    this.payment.set(null);

    forkJoin({

      order: this.orderService.getMyOrder(
        this.orderId
      ),

      payment: this.paymentService
        .getMyPaymentByOrderId(this.orderId)
        .pipe(

          catchError((error: HttpErrorResponse) => {

            if (error.status === 404) {

              this.paymentError.set(
                'Payment has not been registered yet.'
              );

            } else {

              this.paymentError.set(
                'Payment information is temporarily unavailable.'
              );

            }

            return of(null);

          })

        )

    })
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() => {
          this.isLoading.set(false);
        })

      )
      .subscribe({

        next: result => {

          this.order.set(result.order);
          this.payment.set(result.payment);

        },

        error: (error: HttpErrorResponse) => {

          this.handleError(error);

        }

      });

  }

  // ========================================
  // Display Helpers
  // ========================================

  formatPaymentMethod(method: string): string {

    switch (method) {

      case 'CashOnDelivery':
        return 'Cash on delivery';

      case 'BankTransfer':
        return 'Bank transfer';

      case 'TestOnlinePayment':
        return 'Test online payment';

      default:
        return method;

    }

  }

  formatStatus(status: string): string {

    return status
      .replace(/([a-z])([A-Z])/g, '$1 $2');

  }

  getStatusClass(status: string): string {

    switch (status) {

      case 'Paid':
      case 'Completed':
      case 'Delivered':
        return 'status-success';

      case 'Pending':
        return 'status-pending';

      case 'Processing':
      case 'Shipped':
        return 'status-progress';

      case 'Cancelled':
      case 'Failed':
      case 'Refunded':
        return 'status-danger';

      default:
        return 'status-neutral';

    }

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
          'Please sign in to view your order.'
        );

        break;

      case 403:

        this.errorMessage.set(
          'You do not have access to this order.'
        );

        break;

      case 404:

        this.errorMessage.set(
          'The requested order could not be found.'
        );

        break;

      default:

        this.errorMessage.set(
          'Something went wrong. Please try again.'
        );

    }

  }

}
