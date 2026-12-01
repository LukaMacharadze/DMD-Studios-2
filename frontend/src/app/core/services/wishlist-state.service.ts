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
  tap,
  map,
  catchError,
  finalize,
  throwError,
  takeUntil,
  Subject
} from 'rxjs';

import { WishlistService } from './wishlist.service';
import { AuthService } from './auth.service';

import { Wishlist } from '../models/wishlist.model';

@Injectable({
  providedIn: 'root'
})
export class WishlistStateService {

  // ========================================
  // Services
  // ========================================

  private readonly wishlistService = inject(WishlistService);
  private readonly authService = inject(AuthService);

  private readonly sessionChanged$ = new Subject<void>();

  // ========================================
  // State
  // ========================================

  private readonly wishlistState = signal<Wishlist | null>(null);

  private readonly loadingState = signal(false);
  private readonly updatingState = signal(false);

  private readonly errorState = signal<string | null>(null);

  readonly wishlist = this.wishlistState.asReadonly();

  readonly isLoading = this.loadingState.asReadonly();
  readonly isUpdating = this.updatingState.asReadonly();

  readonly errorMessage = this.errorState.asReadonly();

  // ========================================
  // Computed State
  // ========================================

  readonly items = computed(
    () => this.wishlist()?.items ?? []
  );

  readonly totalItems = computed(
    () => this.wishlist()?.totalItems ?? 0
  );

  readonly isEmpty = computed(
    () => this.items().length === 0
  );

  readonly productIds = computed(
    () => new Set(
      this.items().map(item => item.productId)
    )
  );

  readonly isLoaded = computed(
    () => this.wishlist() !== null
  );

  // ========================================
  // Session Synchronization
  // ========================================

  constructor() {

    effect(onCleanup => {

      const user = this.authService.currentUser();

      untracked(() => {

        this.sessionChanged$.next();

        this.reset();

        if (
          !user ||
          !user.roles.includes('Customer')
        ) {
          return;
        }

        const subscription = this.loadWishlist().subscribe({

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
  // Load Wishlist
  // ========================================

  loadWishlist(): Observable<Wishlist> {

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

      return this.wishlistService.getWishlist().pipe(

        takeUntil(this.sessionChanged$),

        tap(wishlist => {

          this.wishlistState.set(wishlist);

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
  // Check Product
  // ========================================

  isInWishlist(productId: number): boolean {

    return this.productIds().has(productId);

  }

  // ========================================
  // Add Item
  // ========================================

  addItem(productId: number): Observable<Wishlist> {

    return this.executeMutation(() =>
      this.wishlistService.addItem(productId)
    );

  }

  // ========================================
  // Remove Item
  // ========================================

  removeItem(productId: number): Observable<Wishlist> {

    return this.executeMutation(() =>
      this.wishlistService.removeItem(productId)
    );

  }

  // ========================================
  // Toggle Item
  // ========================================

  toggleItem(productId: number): Observable<Wishlist> {

    return defer(() => {

      if (!this.isLoaded()) {
        return EMPTY;
      }

      if (this.isInWishlist(productId)) {

        return this.removeItem(productId);

      }

      return this.addItem(productId);

    });

  }

  // ========================================
  // Clear Wishlist
  // ========================================

  clearWishlist(): Observable<Wishlist> {

    return this.executeMutation(() =>

      this.wishlistService.clearWishlist().pipe(

        map((): Wishlist => ({
          totalItems: 0,
          items: []
        }))

      )

    );

  }

  // ========================================
  // Mutation Handler
  // ========================================

  private executeMutation(
    operation: () => Observable<Wishlist>
  ): Observable<Wishlist> {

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

        takeUntil(this.sessionChanged$),

        tap(wishlist => {

          this.wishlistState.set(wishlist);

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

    this.wishlistState.set(null);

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
        'Please sign in to manage your wishlist.'
      );

      return;

    }

    if (error.status === 403) {

      this.errorState.set(
        'Your account cannot access the wishlist.'
      );

      return;

    }

    if (error.status === 404) {

      this.errorState.set(
        'The requested product was not found.'
      );

      return;

    }

    if (error.status === 400 || error.status === 409) {

      const detail = error.error?.detail;

      this.errorState.set(
        typeof detail === 'string' && detail.trim()
          ? detail
          : 'Unable to update your wishlist.'
      );

      return;

    }

    this.errorState.set(
      'Something went wrong. Please try again.'
    );

  }

}