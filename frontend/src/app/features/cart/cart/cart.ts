import {
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal
} from '@angular/core';

import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Observable, finalize } from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  LucideAngularModule,
  ShoppingBag,
  ArrowLeft,
  ArrowRight,
  Minus,
  Plus,
  Trash2,
  RefreshCw,
  AlertCircle,
  ShieldCheck,
  Truck,
  Package,
  X,
  CheckCircle
} from 'lucide-angular';

import {
  Cart as CartModel,
  CartItem
} from '../../../core/models/cart.model';

import {
  CartStateService
} from '../../../core/services/cart-state.service';

import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-cart',
  imports: [
    RouterLink,
    DecimalPipe,
    LucideAngularModule
  ],
  templateUrl: './cart.html',
  styleUrl: './cart.scss'
})
export class Cart implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly cartState = inject(CartStateService);

  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Icons
  // ========================================

  readonly ShoppingBagIcon = ShoppingBag;

  readonly ArrowLeftIcon = ArrowLeft;
  readonly ArrowRightIcon = ArrowRight;

  readonly MinusIcon = Minus;
  readonly PlusIcon = Plus;

  readonly TrashIcon = Trash2;
  readonly RefreshIcon = RefreshCw;

  readonly AlertCircleIcon = AlertCircle;
  readonly CheckCircleIcon = CheckCircle;

  readonly ShieldCheckIcon = ShieldCheck;
  readonly TruckIcon = Truck;
  readonly PackageIcon = Package;

  readonly CloseIcon = X;

  // ========================================
  // Cart State
  // ========================================

  readonly cart = this.cartState.cart;

  readonly items = this.cartState.items;

  readonly isLoading = this.cartState.isLoading;

  readonly isUpdating = this.cartState.isUpdating;

  readonly errorMessage = this.cartState.errorMessage;

  readonly totalItems = this.cartState.totalItems;

  readonly totalQuantity = this.cartState.totalQuantity;

  readonly subtotal = this.cartState.subtotal;

  readonly discountAmount = this.cartState.discountAmount;

  readonly totalAmount = this.cartState.totalAmount;

  readonly isEmpty = this.cartState.isEmpty;

  readonly hasUnavailableItems =
    this.cartState.hasUnavailableItems;

  readonly canCheckout = this.cartState.canCheckout;

  // ========================================
  // Local State
  // ========================================

  readonly updatingItemId = signal<number | null>(null);

  readonly isClearingCart = signal(false);

  readonly showClearConfirmation = signal(false);

  readonly successMessage = signal<string | null>(null);

  readonly isBusy = computed(
    () => this.isLoading() || this.isUpdating()
  );

  readonly hasDiscount = computed(
    () => this.discountAmount() > 0
  );

  readonly itemCountLabel = computed(() => {

    const quantity = this.totalQuantity();

    return `${quantity} ${quantity === 1 ? 'item' : 'items'}`;

  });

  // ========================================
  // Fallback Image
  // ========================================

  readonly fallbackImage =
    'data:image/svg+xml;charset=UTF-8,' +
    encodeURIComponent(`
      <svg xmlns="http://www.w3.org/2000/svg"
           width="600"
           height="600"
           viewBox="0 0 600 600">

        <rect width="600"
              height="600"
              fill="#eeece7"/>

        <g fill="none"
           stroke="#a68a64"
           stroke-width="2">

          <rect x="255"
                y="210"
                width="90"
                height="70"
                rx="3"/>

          <circle cx="278"
                  cy="230"
                  r="6"/>

          <path d="M255 270 L282 245 L305 265 L325 240 L345 260"/>

        </g>

        <text x="300"
              y="330"
              text-anchor="middle"
              font-family="Georgia, serif"
              font-size="22"
              fill="#1c1c1c">
          DMD. STUDIOS
        </text>

        <text x="300"
              y="360"
              text-anchor="middle"
              font-family="Arial, sans-serif"
              font-size="10"
              letter-spacing="2"
              fill="#737373">
          IMAGE COMING SOON
        </text>

      </svg>
    `);

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadCart();

  }

  // ========================================
  // Load Cart
  // ========================================

  loadCart(): void {

    if (this.isBusy()) {
      return;
    }

    this.successMessage.set(null);

    this.cartState.loadCart().pipe(

      takeUntilDestroyed(this.destroyRef)

    ).subscribe({

      error: () => {
        // Error is managed by CartStateService.
      }

    });

  }

  // ========================================
  // Product Images
  // ========================================

  getProductImage(item: CartItem): string {

    if (!item.imageUrl?.trim()) {
      return this.fallbackImage;
    }

    try {

      const url = new URL(
        item.imageUrl,
        environment.baseUrl
      );

      if (
        url.protocol !== 'http:' &&
        url.protocol !== 'https:'
      ) {
        return this.fallbackImage;
      }

      return url.href;

    } catch {

      return this.fallbackImage;

    }

  }

  handleImageError(event: Event): void {

    const image = event.target as HTMLImageElement;

    if (image.src === this.fallbackImage) {
      return;
    }

    image.src = this.fallbackImage;

  }

  // ========================================
  // Quantity Validation
  // ========================================

  canDecreaseQuantity(item: CartItem): boolean {

    return (
      !this.isBusy() &&
      item.isProductActive &&
      item.availableStock > 0 &&
      item.quantity > 1
    );

  }

  canIncreaseQuantity(item: CartItem): boolean {

    return (
      !this.isBusy() &&
      item.isProductActive &&
      item.isAvailable &&
      item.quantity < item.availableStock
    );

  }

  // ========================================
  // Quantity Management
  // ========================================

  decreaseQuantity(item: CartItem): void {

    if (!this.canDecreaseQuantity(item)) {
      return;
    }

    const quantity = Math.min(
      item.quantity - 1,
      item.availableStock
    );

    this.updateQuantity(item, quantity);

  }

  increaseQuantity(item: CartItem): void {

    if (!this.canIncreaseQuantity(item)) {
      return;
    }

    this.updateQuantity(
      item,
      item.quantity + 1
    );

  }

  private updateQuantity(
    item: CartItem,
    quantity: number
  ): void {

    if (
      this.isBusy() ||
      !item.isProductActive ||
      !Number.isInteger(quantity) ||
      quantity < 1 ||
      quantity > item.availableStock ||
      quantity === item.quantity
    ) {
      return;
    }

    this.executeItemOperation(
      item.id,
      this.cartState.updateQuantity(
        item.id,
        quantity
      )
    );

  }

  // ========================================
  // Remove Item
  // ========================================

  removeItem(item: CartItem): void {

    if (this.isBusy()) {
      return;
    }

    this.executeItemOperation(
      item.id,
      this.cartState.removeItem(item.id),
      `${item.productName} removed from your cart.`
    );

  }

  // ========================================
  // Item Operation Handler
  // ========================================

  private executeItemOperation(
    itemId: number,
    operation: Observable<CartModel>,
    message?: string
  ): void {

    if (this.isBusy()) {
      return;
    }

    this.successMessage.set(null);

    this.updatingItemId.set(itemId);

    operation.pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => {

        this.updatingItemId.set(null);

      })

    ).subscribe({

      next: () => {

        if (message) {

          this.successMessage.set(message);

        }

      },

      error: () => {
        // Error is managed by CartStateService.
      }

    });

  }

  // ========================================
  // Clear Cart Confirmation
  // ========================================

  openClearConfirmation(): void {

    if (
      this.isBusy() ||
      this.isEmpty()
    ) {
      return;
    }

    this.showClearConfirmation.set(true);

  }

  closeClearConfirmation(): void {

    if (this.isClearingCart()) {
      return;
    }

    this.showClearConfirmation.set(false);

  }

  // ========================================
  // Clear Cart
  // ========================================

  clearCart(): void {

    if (
      this.isBusy() ||
      this.isEmpty() ||
      !this.showClearConfirmation()
    ) {
      return;
    }

    this.successMessage.set(null);

    this.isClearingCart.set(true);

    this.cartState.clearCart().pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => {

        this.isClearingCart.set(false);

      })

    ).subscribe({

      next: () => {

        this.showClearConfirmation.set(false);

        this.successMessage.set(
          'Your shopping cart has been cleared.'
        );

      },

      error: () => {

        this.showClearConfirmation.set(false);

      }

    });

  }

  // ========================================
  // Availability Information
  // ========================================

  getAvailabilityMessage(item: CartItem): string {

    if (!item.isProductActive) {

      return 'This product is no longer available.';

    }

    if (item.availableStock <= 0) {

      return 'Currently out of stock.';

    }

    if (item.quantity > item.availableStock) {

      return `Only ${item.availableStock} ${
        item.availableStock === 1 ? 'item' : 'items'
      } available. Please reduce the quantity.`;

    }

    if (!item.isAvailable) {

      return 'This product is currently unavailable.';

    }

    return 'In stock';

  }

  // ========================================
  // Notification Management
  // ========================================

  dismissSuccessMessage(): void {

    this.successMessage.set(null);

  }

}