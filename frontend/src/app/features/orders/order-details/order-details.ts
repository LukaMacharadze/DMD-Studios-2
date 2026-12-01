import {
  Component,
  OnInit,
  DestroyRef,
  inject,
  signal
} from '@angular/core';

import {
  DatePipe,
  DecimalPipe
} from '@angular/common';

import {
  ActivatedRoute,
  RouterLink
} from '@angular/router';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  finalize
} from 'rxjs';

import {
  LucideAngularModule,
  ArrowLeft,
  ArrowRight,
  Package,
  MapPin,
  CreditCard,
  Clock,
  CheckCircle,
  AlertCircle,
  RefreshCw,
  Truck,
  UserRound,
  XCircle
} from 'lucide-angular';

import { OrderService } from '../../../core/services/order.service';
import { PaymentService } from '../../../core/services/payment.service';

import { Order } from '../../../core/models/order.model';
import { Payment } from '../../../core/models/payment.model';

@Component({
  selector: 'app-order-details',
  imports: [
    RouterLink,
    DatePipe,
    DecimalPipe,
    LucideAngularModule
  ],
  templateUrl: './order-details.html',
  styleUrl: './order-details.scss'
})
export class OrderDetails implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly orderService = inject(OrderService);
  private readonly paymentService = inject(PaymentService);
  private readonly destroyRef = inject(DestroyRef);

  // Icons

  readonly ArrowLeftIcon = ArrowLeft;
  readonly ArrowRightIcon = ArrowRight;
  readonly PackageIcon = Package;
  readonly MapPinIcon = MapPin;
  readonly CreditCardIcon = CreditCard;
  readonly ClockIcon = Clock;
  readonly CheckCircleIcon = CheckCircle;
  readonly AlertCircleIcon = AlertCircle;
  readonly RefreshIcon = RefreshCw;
  readonly TruckIcon = Truck;
  readonly UserIcon = UserRound;
  readonly XCircleIcon = XCircle;

  // State

  readonly order = signal<Order | null>(null);
  readonly payment = signal<Payment | null>(null);

  readonly isLoading = signal(true);
  readonly isPaymentLoading = signal(false);
  readonly isCancelling = signal(false);

  readonly errorMessage = signal<string | null>(null);
  readonly paymentError = signal<string | null>(null);
  readonly actionError = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly showCancelDialog = signal(false);

  private orderId = 0;

  ngOnInit(): void {

    const id = Number(
      this.route.snapshot.paramMap.get('orderId')
    );

    if (!Number.isSafeInteger(id) || id <= 0) {

      this.errorMessage.set('Invalid order ID.');
      this.isLoading.set(false);

      return;
    }

    this.orderId = id;

    this.loadOrder();

  }

  // Load order

  loadOrder(): void {

    if (!this.orderId) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.orderService.getMyOrder(this.orderId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({

        next: order => {

          this.order.set(order);

          this.loadPayment();

        },

        error: error => {

          this.errorMessage.set(
            error.status === 404
              ? 'The requested order was not found.'
              : error.error?.detail ||
                'Unable to load order details.'
          );

        }

      });

  }

  // Load payment

  loadPayment(): void {

    this.isPaymentLoading.set(true);
    this.paymentError.set(null);
    this.payment.set(null);

    this.paymentService
      .getMyPaymentByOrderId(this.orderId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.isPaymentLoading.set(false)
        )
      )
      .subscribe({

        next: payment => {

          this.payment.set(payment);

        },

        error: error => {

          this.paymentError.set(
            error.status === 404
              ? 'No payment information is available.'
              : 'Unable to load payment information.'
          );

        }

      });

  }

  // Order cancellation

  canCancel(): boolean {

    return this.order()?.status === 'Pending';

  }

  openCancelDialog(): void {

    if (!this.canCancel() || this.isCancelling()) {
      return;
    }

    this.actionError.set(null);
    this.showCancelDialog.set(true);

  }

  closeCancelDialog(): void {

    if (!this.isCancelling()) {
      this.showCancelDialog.set(false);
    }

  }

  cancelOrder(): void {

    if (!this.canCancel() || this.isCancelling()) {
      return;
    }

    this.isCancelling.set(true);
    this.actionError.set(null);
    this.successMessage.set(null);

    this.orderService.cancelMyOrder(this.orderId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.isCancelling.set(false)
        )
      )
      .subscribe({

        next: () => {

          this.showCancelDialog.set(false);

          this.successMessage.set(
            'Your order has been cancelled successfully.'
          );

          this.loadOrder();

        },

        error: error => {

          this.actionError.set(
            error.error?.detail ||
            'Unable to cancel this order.'
          );

        }

      });

  }

  // Formatting

  getStatusClass(status: string): string {

    return `status-${status.toLowerCase()}`;

  }

  getPaymentMethodLabel(method: string): string {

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

}