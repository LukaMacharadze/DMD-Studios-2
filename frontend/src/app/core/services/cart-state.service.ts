import {
  Injectable,
  inject,
  signal,
  computed,
  effect,
  untracked
} from '@angular/core';

import { HttpErrorResponse } from '@angular/common/http';

import {
  Observable,
  EMPTY,
  defer,
  switchMap,
  tap,
  catchError,
  finalize,
  throwError,
  takeUntil,
  Subject
} from 'rxjs';

import { CartService } from './cart.service';
import { AuthService } from './auth.service';

import { Cart } from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartStateService {

  // ========================================
  // Services
  // ========================================

  private readonly cartService = inject(CartService);
  private readonly authService = inject(AuthService);

  private readonly sessionChanged$ = new Subject<void>();

  // ========================================
  // State
  // ========================================

  private readonly cartState = signal<Cart | null>(null);

  private readonly loadingState = signal(false);
  private readonly updatingState = signal(false);

  private readonly errorState = signal<string | null>(null);

  readonly cart = this.cartState.asReadonly();

  readonly isLoading = this.loadingState.asReadonly();
  readonly isUpdating = this.updatingState.asReadonly();

  readonly errorMessage = this.errorState.asReadonly();

  // ========================================
  // Computed State
  // ========================================

  readonly items = computed(
    () => this.cart()?.items ?? []
  );

  readonly totalItems = computed(
    () => this.cart()?.totalItems ?? 0
  );

  readonly totalQuantity = computed(
    () => this.cart()?.totalQuantity ?? 0
  );

  readonly subtotal = computed(
    () => this.cart()?.subtotal ?? 0
  );

  readonly discountAmount = computed(
    () => this.cart()?.discountAmount ?? 0
  );

  readonly totalAmount = computed(
    () => this.cart()?.totalAmount ?? 0
  );

  readonly isEmpty = computed(
    () => this.items().length === 0
  );

  readonly hasUnavailableItems = computed(
    () => this.cart()?.hasUnavailableItems ?? false
  );

  readonly canCheckout = computed(
    () =>
      this.cart() !== null &&
      !this.isEmpty() &&
      !this.hasUnavailableItems() &&
      !this.isLoading() &&
      !this.isUpdating() &&
      !this.errorMessage()
  );

  // ========================================
  // Session Synchronization
  // ========================================

  constructor() {

    effect(onCleanup => {

      // Track authentication state only.

      const user = this.authService.currentUser();

      untracked(() => {

        // Cancel requests from the previous session.

        this.sessionChanged$.next();

        // Reset previous cart data.

        this.reset();

        if (
          !user ||
          !user.roles.includes('Customer')
        ) {
          return;
        }

        // Load the cart without tracking
        // internal cart signals.

        const subscription = this.loadCart().subscribe({

          error: () => {
            // Error is handled by the service.
          }

        });

        onCleanup(() => {

          untracked(() => {
            subscription.unsubscribe();
          });

        });

      });

    });

  }

  // ========================================
  // Load Cart
  // ========================================

  loadCart(): Observable<Cart> {

    return defer(() => {

      if (
        !this.authService.getToken() ||
        !this.authService.isCustomer() ||
        this.isLoading() ||
        this.isUpdating()
      ) {
        return EMPTY;
      }

      this.loadingState.set(true);
      this.errorState.set(null);

      return this.cartService.getCart().pipe(

        takeUntil(this.sessionChanged$),

        tap(cart => {

          this.cartState.set(cart);

        }),

        catchError(error => {

          this.handleError(error);

          return throwError(() => error);

        }),

        finalize(() => {

          this.loadingState.set(false);

        })

      );

    });

  }

  // ========================================
  // Add Item
  // ========================================

  addItem(
    productId: number,
    quantity: number = 1
  ): Observable<Cart> {

    return this.executeMutation(() =>
      this.cartService.addItem({
        productId,
        quantity
      })
    );

  }

  // ========================================
  // Update Quantity
  // ========================================

  updateQuantity(
    itemId: number,
    quantity: number
  ): Observable<Cart> {

    return this.executeMutation(() =>
      this.cartService.updateItem(
        itemId,
        { quantity }
      )
    );

  }

  // ========================================
  // Remove Item
  // ========================================

  removeItem(itemId: number): Observable<Cart> {

    return this.executeMutation(() =>
      this.cartService.removeItem(itemId)
    );

  }

  // ========================================
  // Clear Cart
  // ========================================

  clearCart(): Observable<Cart> {

    return this.executeMutation(() =>
      this.cartService.clearCart()
    );

  }

  // ========================================
  // Mutation Handler
  // ========================================

  private executeMutation(
    operation: () => Observable<unknown>
  ): Observable<Cart> {

    return defer(() => {

      if (
        !this.authService.getToken() ||
        !this.authService.isCustomer() ||
        this.isUpdating() ||
        this.isLoading()
      ) {
        return EMPTY;
      }

      this.updatingState.set(true);
      this.errorState.set(null);

      return operation().pipe(

        switchMap(() =>
          this.cartService.getCart()
        ),

        takeUntil(this.sessionChanged$),

        tap(cart => {

          this.cartState.set(cart);

        }),

        catchError(error => {

          this.handleError(error);

          return throwError(() => error);

        }),

        finalize(() => {

          this.updatingState.set(false);

        })

      );

    });

  }

  // ========================================
  // Reset State
  // ========================================

  private reset(): void {

    this.cartState.set(null);

    this.loadingState.set(false);
    this.updatingState.set(false);

    this.errorState.set(null);

  }

  clearError(): void {

    this.errorState.set(null);

  }

  // ========================================
  // Error Handling
  // ========================================

  private handleError(error: HttpErrorResponse): void {

    if (error.status === 0) {

      this.errorState.set(
        'Unable to connect to the server.'
      );

      return;

    }

    if (error.status === 401) {

      this.errorState.set(
        'Please sign in to continue.'
      );

      return;

    }

    if (error.status === 403) {

      this.errorState.set(
        'Your account cannot access the shopping cart.'
      );

      return;

    }

    if (error.status === 404) {

      this.errorState.set(
        'The requested product or cart item was not found.'
      );

      return;

    }

    if (error.status === 400 || error.status === 409) {

      const detail = error.error?.detail;

      this.errorState.set(
        typeof detail === 'string' && detail.trim()
          ? detail
          : 'Unable to update the cart. Please check product availability.'
      );

      return;

    }

    this.errorState.set(
      'Something went wrong. Please try again.'
    );

  }

}