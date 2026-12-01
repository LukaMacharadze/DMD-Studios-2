import {
  Component,
  inject,
  signal,
  computed,
  OnInit,
  DestroyRef
} from '@angular/core';

import { HttpErrorResponse } from '@angular/common/http';
import { catchError, finalize, of, switchMap, throwError } from 'rxjs';
import { DecimalPipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  takeUntilDestroyed,
  toSignal
} from '@angular/core/rxjs-interop';

import {
  LucideAngularModule,
  ArrowLeft,
  ArrowRight,
  ShoppingBag,
  Truck,
  CreditCard,
  Banknote,
  Landmark,
  ShieldCheck,
  CheckCircle,
  AlertCircle,
  RefreshCw,
  MapPin,
  UserRound,
  Package
} from 'lucide-angular';

import { AuthService } from '../../../core/services/auth.service';
import { CartStateService } from '../../../core/services/cart-state.service';
import { DeliveryMethodService } from '../../../core/services/delivery-method.service';

import { DeliveryMethod } from '../../../core/models/delivery-method.model';
import { OrderService } from '../../../core/services/order.service';
import { PaymentService } from '../../../core/services/payment.service';
import { CreateOrderRequest, Order } from '../../../core/models/order.model';
import { PaymentMethod, PaymentMethodName } from '../../../core/models/payment.model';

@Component({
  selector: 'app-checkout',
  imports: [
    RouterLink,
    DecimalPipe,
    ReactiveFormsModule,
    LucideAngularModule
  ],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss'
})
export class Checkout implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly router = inject(Router);
  private readonly orderService = inject(OrderService);
  private readonly paymentService = inject(PaymentService);
  private readonly authService = inject(AuthService);
  private readonly cartState = inject(CartStateService);
  private readonly deliveryService = inject(DeliveryMethodService);
  private readonly fb = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Icons
  // ========================================

  readonly ArrowLeftIcon = ArrowLeft;
  readonly ArrowRightIcon = ArrowRight;
  readonly ShoppingBagIcon = ShoppingBag;
  readonly TruckIcon = Truck;
  readonly CreditCardIcon = CreditCard;
  readonly BanknoteIcon = Banknote;
  readonly LandmarkIcon = Landmark;
  readonly ShieldCheckIcon = ShieldCheck;
  readonly CheckCircleIcon = CheckCircle;
  readonly AlertCircleIcon = AlertCircle;
  readonly RefreshIcon = RefreshCw;
  readonly MapPinIcon = MapPin;
  readonly UserIcon = UserRound;
  readonly PackageIcon = Package;

  // ========================================
  // Cart State
  // ========================================

  readonly cart = this.cartState.cart;
  readonly items = this.cartState.items;

  readonly totalQuantity = this.cartState.totalQuantity;
  readonly subtotal = this.cartState.subtotal;
  readonly discountAmount = this.cartState.discountAmount;
  readonly cartTotal = this.cartState.totalAmount;

  readonly isCartLoading = this.cartState.isLoading;
  readonly cartError = this.cartState.errorMessage;
  readonly isEmpty = this.cartState.isEmpty;
  readonly canCheckout = this.cartState.canCheckout;
  readonly hasUnavailableItems =
    this.cartState.hasUnavailableItems;

  // ========================================
  // Delivery State
  // ========================================

  readonly deliveryMethods = signal<DeliveryMethod[]>([]);

  readonly isDeliveryLoading = signal(false);
  readonly deliveryError = signal<string | null>(null);

  // ========================================
  // Payment Methods
  // ========================================

  readonly PaymentMethod = PaymentMethod;
  readonly paymentMethods = [
    {
      value: PaymentMethod.CashOnDelivery,
      title: 'Cash on delivery',
      description: 'Pay when your order is delivered.',
      icon: Banknote
    },
    {
      value: PaymentMethod.BankTransfer,
      title: 'Bank transfer',
      description: 'Payment via bank transfer.',
      icon: Landmark
    },
    {
      value: PaymentMethod.TestOnlinePayment,
      title: 'Test online payment',
      description: 'Simulated payment. No real charge.',
      icon: CreditCard
    }
  ];

  // ========================================
  // Checkout Form
  // ========================================

  readonly checkoutForm = this.fb.nonNullable.group({

    recipientName: [
      '',
      [
        Validators.required,
        Validators.maxLength(100),
        Validators.pattern(/\S/)
      ]
    ],

    recipientPhone: [
      '',
      [
        Validators.required,
        Validators.pattern(/^\+?[0-9\s()-]{7,20}$/)
      ]
    ],

    shippingCity: [
      '',
      [
        Validators.required,
        Validators.maxLength(100),
        Validators.pattern(/\S/)
      ]
    ],

    shippingAddress: [
      '',
      [
        Validators.required,
        Validators.maxLength(300),
        Validators.pattern(/\S/)
      ]
    ],

    customerNote: [
      '',
      Validators.maxLength(500)
    ],

    deliveryMethodId: [
      0,
      [
        Validators.required,
        Validators.min(1)
      ]
    ],

    paymentMethod: this.fb.nonNullable.control<PaymentMethod>(
      PaymentMethod.CashOnDelivery, Validators.required
    )

  });

  // ========================================
  // Reactive Form Signals
  // ========================================

  private readonly formValue = toSignal(
    this.checkoutForm.valueChanges,
    {
      initialValue: this.checkoutForm.getRawValue()
    }
  );

  private readonly formStatus = toSignal(
    this.checkoutForm.statusChanges,
    {
      initialValue: this.checkoutForm.status
    }
  );

  // ========================================
  // Computed State
  // ========================================

  readonly selectedDelivery = computed(() => {

    const id = this.formValue().deliveryMethodId;

    return this.deliveryMethods().find(
      method => method.id === id
    ) ?? null;

  });

  readonly selectedPayment = computed(
    () => this.formValue().paymentMethod
  );

  readonly deliveryPrice = computed(
    () => this.selectedDelivery()?.price ?? 0
  );

  readonly estimatedTotal = computed(
    () =>
      Math.round(
        (this.cartTotal() + this.deliveryPrice()) * 100
      ) / 100
  );

  readonly hasDiscount = computed(
    () => this.discountAmount() > 0
  );

  readonly isFormReady = computed(
    () =>
      this.formStatus() === 'VALID' &&
      this.canCheckout() &&
      this.selectedDelivery() !== null &&
      !this.isDeliveryLoading() &&
      !this.deliveryError()
  );

  readonly submitted = signal(false);

  readonly previewMessage = signal<string | null>(null);

  // ========================================
  // Initialization
  // ========================================

  ngOnInit(): void {

    this.prefillCustomerInformation();

    this.loadDeliveryMethods();

    this.refreshCart();

  }

  private prefillCustomerInformation(): void {

    const user = this.authService.currentUser();

    if (!user) {
      return;
    }

    this.checkoutForm.patchValue({
      recipientName:
        `${user.firstName} ${user.lastName}`.trim()
    });

  }

  // ========================================
  // Load Cart
  // ========================================

  refreshCart(): void {

    this.cartState.loadCart()
      .pipe(
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        error: () => {}
      });

  }

  // ========================================
  // Load Delivery Methods
  // ========================================

  loadDeliveryMethods(): void {

    if (this.isDeliveryLoading()) {
      return;
    }

    this.isDeliveryLoading.set(true);
    this.deliveryError.set(null);

    this.deliveryService.getAll()
      .pipe(
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({

        next: methods => {

          const activeMethods = methods.filter(
            method => method.isActive
          );

          this.deliveryMethods.set(activeMethods);

          const selectedId =
            this.checkoutForm.controls.deliveryMethodId.value;

          if (!activeMethods.some(
            method => method.id === selectedId
          )) {

            this.checkoutForm.controls.deliveryMethodId
              .setValue(0);

          }

          this.isDeliveryLoading.set(false);

        },

        error: () => {

          this.deliveryError.set(
            'Unable to load delivery methods.'
          );

          this.isDeliveryLoading.set(false);

        }

      });

  }

  // ========================================
  // Delivery Selection
  // ========================================

  selectDelivery(methodId: number): void {

    this.checkoutForm.controls.deliveryMethodId
      .setValue(methodId);

    this.previewMessage.set(null);

  }

  isDeliverySelected(methodId: number): boolean {

    return this.selectedDelivery()?.id === methodId;

  }

  formatDeliveryEstimate(method: DeliveryMethod): string {

    const min = method.estimatedMinDays;
    const max = method.estimatedMaxDays;

    if (min === 0 && max === 0) {
      return 'Same day';
    }

    if (min === max) {
      return `${min} ${min === 1 ? 'day' : 'days'}`;
    }

    return `${min}–${max} days`;

  }

  // ========================================
  // Payment Selection
  // ========================================

  selectPayment(method: PaymentMethod): void {

    this.checkoutForm.controls.paymentMethod
      .setValue(method);

    this.previewMessage.set(null);

  }

  // ========================================
  // Validation
  // ========================================

  isFieldInvalid(
    field: keyof typeof this.checkoutForm.controls
  ): boolean {

    const control = this.checkoutForm.controls[field];

    return control.invalid &&
      (control.touched || this.submitted());

  }

  // ========================================
  // Checkout Preview
  // ========================================

  readonly isSubmitting = signal(false);
  readonly submissionError = signal<string | null>(null);
  readonly createdOrder = signal<Order | null>(null);
  readonly uncertainOrder = signal(false);
  readonly paymentCreated = signal(false);
  private pendingMethod: PaymentMethodName = 'CashOnDelivery';

  onSubmit(): void {
    if (this.isSubmitting() || this.createdOrder() || this.uncertainOrder()) return;
    this.submitted.set(true);
    this.checkoutForm.markAllAsTouched();
    this.submissionError.set(null);
    if (!this.isFormReady()) return;

    const form = this.checkoutForm.getRawValue();
    const request: CreateOrderRequest = {
      deliveryMethodId: form.deliveryMethodId,
      recipientName: form.recipientName.trim(),
      recipientPhone: form.recipientPhone.trim(),
      shippingCity: form.shippingCity.trim(),
      shippingAddress: form.shippingAddress.trim(),
      customerNote: form.customerNote.trim() || null
    };
    const methods: Record<PaymentMethod, PaymentMethodName> = {
      [PaymentMethod.CashOnDelivery]: 'CashOnDelivery',
      [PaymentMethod.BankTransfer]: 'BankTransfer',
      [PaymentMethod.TestOnlinePayment]: 'TestOnlinePayment'
    };
    this.pendingMethod = methods[form.paymentMethod];
    this.isSubmitting.set(true);
    this.orderService.createOrder(request).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: order => {
        this.createdOrder.set(order);
        this.isSubmitting.set(false);
        this.retryPayment();
      },
      error: (error: HttpErrorResponse) => {
        this.isSubmitting.set(false);
        if (error.status === 0 || error.status >= 500) {
          this.uncertainOrder.set(true);
          this.submissionError.set('Order creation could not be confirmed. Check your orders before placing another order.');
        } else {
          this.submissionError.set(this.errorText(error, 'Unable to create your order.'));
        }
      }
    });
  }

  retryPayment(): void {
    const order = this.createdOrder();
    if (!order || this.isSubmitting() || this.paymentCreated()) return;
    this.isSubmitting.set(true);
    this.submissionError.set(null);
    this.paymentService.getMyPaymentByOrderId(order.id).pipe(
      catchError((error: HttpErrorResponse) => error.status === 404
        ? this.paymentService.createPayment({ orderId: order.id, paymentMethod: this.pendingMethod })
        : throwError(() => error)),
      switchMap(() => {
        this.paymentCreated.set(true);
        return this.cartState.loadCart().pipe(catchError(() => of(null)));
      }),
      finalize(() => this.isSubmitting.set(false)),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      error: (error: HttpErrorResponse) => {
        this.submissionError.set(this.errorText(error, 'Order created, but payment registration could not be confirmed. Please retry.'));
      },
      complete: () => {
        if (this.paymentCreated() && !this.destroyRef.destroyed) this.openConfirmation();
      }
    });
  }

  openConfirmation(): void {
    const order = this.createdOrder();
    if (order && this.paymentCreated()) {
      void this.router.navigate(['/order-confirmation', order.id]);
    }
  }

  private errorText(error: HttpErrorResponse, fallback: string): string {
    const detail = error.error?.detail;
    return typeof detail === 'string' && detail.trim() ? detail : fallback;
  }
}
