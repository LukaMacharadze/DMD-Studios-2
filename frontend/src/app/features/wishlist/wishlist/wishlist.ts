import {
  Component,
  inject,
  signal,
  computed
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { WishlistStateService } from '../../../core/services/wishlist-state.service';
import { CartStateService } from '../../../core/services/cart-state.service';

import { WishlistItem } from '../../../core/models/wishlist.model';

import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink
  ],
  templateUrl: './wishlist.html',
  styleUrl: './wishlist.scss'
})
export class WishlistPage {

  // ========================================
  // Services
  // ========================================

  private readonly wishlistState = inject(WishlistStateService);
  private readonly cartState = inject(CartStateService);

  // ========================================
  // Local State
  // ========================================

  private readonly addingToCart = signal(false);

  private readonly localError = signal<string | null>(null);

  readonly successMessage = signal<string | null>(null);

  // ========================================
  // Shared Wishlist State
  // ========================================

  readonly wishlist = this.wishlistState.wishlist;

  readonly isLoading = this.wishlistState.isLoading;

  readonly isUpdating = computed(() =>
    this.wishlistState.isUpdating() ||
    this.addingToCart()
  );

  readonly errorMessage = computed(() =>
    this.localError() ||
    this.wishlistState.errorMessage()
  );

  // ========================================
  // Load Wishlist
  // ========================================

  loadWishlist(): void {

    if (this.isLoading() || this.isUpdating()) {
      return;
    }

    this.clearMessages();

    this.wishlistState.loadWishlist().subscribe({

      error: () => {
        // Error is handled by WishlistStateService.
      }

    });

  }

  // ========================================
  // Remove Item
  // ========================================

  removeItem(item: WishlistItem): void {

    if (this.isUpdating() || this.isLoading()) {
      return;
    }

    this.clearMessages();

    this.wishlistState.removeItem(item.productId)
      .subscribe({

        next: () => {

          this.successMessage.set(
            'Item removed from your wishlist.'
          );

        },

        error: () => {
          // Error is handled by WishlistStateService.
        }

      });

  }

  // ========================================
  // Clear Wishlist
  // ========================================

  clearWishlist(): void {

    if (
      this.isUpdating() ||
      this.isLoading() ||
      !this.wishlist()?.items.length
    ) {
      return;
    }

    const confirmed = window.confirm(
      'Are you sure you want to clear your wishlist?'
    );

    if (!confirmed) {
      return;
    }

    this.clearMessages();

    this.wishlistState.clearWishlist()
      .subscribe({

        next: () => {

          this.successMessage.set(
            'Your wishlist has been cleared.'
          );

        },

        error: () => {
          // Error is handled by WishlistStateService.
        }

      });

  }

  // ========================================
  // Add To Cart
  // ========================================

  addToCart(item: WishlistItem): void {

    if (
      !item.isActive ||
      this.isUpdating() ||
      this.isLoading() ||
      this.cartBusy
    ) {
      return;
    }

    this.clearMessages();

    this.addingToCart.set(true);

    this.cartState.addItem(item.productId, 1)
      .pipe(

        finalize(() => {
          this.addingToCart.set(false);
        })

      )
      .subscribe({

        next: () => {

          this.successMessage.set(
            `${item.productName} has been added to your cart.`
          );

        },

        error: error => {

          const detail = error.error?.detail;

          this.localError.set(

            typeof detail === 'string' && detail.trim()
              ? detail
              : this.cartState.errorMessage() ||
                'Unable to add this item to your cart.'

          );

        }

      });

  }

  // ========================================
  // Image URL
  // ========================================

  getImageUrl(imageUrl: string | null): string | null {

    if (!imageUrl) {
      return null;
    }

    if (
      imageUrl.startsWith('http://') ||
      imageUrl.startsWith('https://')
    ) {
      return imageUrl;
    }

    return `${environment.baseUrl.replace(/\/$/, '')}/${imageUrl.replace(/^\//, '')}`;

  }

  // ========================================
  // Cart State
  // ========================================

  get cartBusy(): boolean {

    return (
      this.cartState.isLoading() ||
      this.cartState.isUpdating()
    );

  }

  // ========================================
  // Messages
  // ========================================

  private clearMessages(): void {

    this.localError.set(null);

    this.successMessage.set(null);

    this.wishlistState.clearError();

  }

}