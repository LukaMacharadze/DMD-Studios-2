import {
  Component,
  input,
  inject,
  computed,
  signal,
  DestroyRef
} from '@angular/core';

import {
  Router,
  RouterLink
} from '@angular/router';

import { DecimalPipe } from '@angular/common';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  LucideAngularModule,
  Heart,
  ArrowUpRight,
  ShoppingBag
} from 'lucide-angular';

import { Product } from '../../../core/models/product.model';

import { AuthService } from '../../../core/services/auth.service';
import { WishlistStateService } from '../../../core/services/wishlist-state.service';

import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-product-card',
  imports: [
    RouterLink,
    DecimalPipe,
    LucideAngularModule
  ],
  templateUrl: './product-card.html',
  styleUrl: './product-card.scss'
})
export class ProductCard {

  // ========================================
  // Services
  // ========================================

  private readonly authService = inject(AuthService);
  private readonly wishlistState = inject(WishlistStateService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Inputs
  // ========================================

  readonly product = input.required<Product>();

  // ========================================
  // Icons
  // ========================================

  readonly HeartIcon = Heart;
  readonly ArrowIcon = ArrowUpRight;
  readonly ShoppingBagIcon = ShoppingBag;

  // ========================================
  // Wishlist State
  // ========================================

  readonly wishlistError = signal<string | null>(null);

  readonly isWishlisted = computed(() =>
    this.wishlistState.isInWishlist(
      this.product().id
    )
  );

  readonly isWishlistBusy = computed(() =>
    this.authService.isCustomer() &&
    (
      this.wishlistState.isLoading() ||
      this.wishlistState.isUpdating()
    )
  );

  // ========================================
  // Product Images
  // ========================================

  private readonly productImages: Record<string, string> = {

    'nordic-sofa':
      'https://images.unsplash.com/photo-1555041469-a586c61ea9bc?auto=format&fit=crop&w=900&q=85',

    'velvet-armchair':
      'https://images.unsplash.com/photo-1567538096630-e0c55bd6374c?auto=format&fit=crop&w=900&q=85',

    'modern-king-bed':
      'https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=900&q=85',

    'marble-dining-table':
      'https://images.unsplash.com/photo-1577140917170-285929fb55b7?auto=format&fit=crop&w=900&q=85'

  };

  private readonly fallbackImage =
    'https://images.unsplash.com/photo-1494438639946-1ebd1d20bf85?auto=format&fit=crop&w=900&q=85';

  // ========================================
  // Image Resolution
  // ========================================

  getProductImage(): string {

    const product = this.product();

    if (product.primaryImageUrl) {

      try {

        const imageUrl = new URL(
          product.primaryImageUrl,
          environment.baseUrl
        );

        if (
          imageUrl.protocol === 'http:' ||
          imageUrl.protocol === 'https:'
        ) {
          return imageUrl.href;
        }

      } catch {
        // Use the product fallback image.
      }

    }

    return this.productImages[product.slug]
      || this.fallbackImage;

  }

  // ========================================
  // Image Error Handling
  // ========================================

  handleImageError(event: Event): void {

    const image = event.target as HTMLImageElement;

    if (image.src !== this.fallbackImage) {
      image.src = this.fallbackImage;
    }

  }

  // ========================================
  // Wishlist Interactions
  // ========================================

  toggleWishlist(event: MouseEvent): void {

    event.preventDefault();
    event.stopPropagation();

    this.wishlistError.set(null);

    if (!this.authService.isAuthenticated()) {

      void this.router.navigate(['/login']);

      return;

    }

    if (!this.authService.isCustomer()) {

      this.wishlistError.set(
        'Wishlist is available for customer accounts only.'
      );

      return;

    }

    if (this.isWishlistBusy()) {
      return;
    }

    if (!this.wishlistState.isLoaded()) {

      this.wishlistState.loadWishlist()
        .pipe(
          takeUntilDestroyed(this.destroyRef)
        )
        .subscribe({

          next: () => {
            this.updateWishlist();
          },

          error: () => {

            this.wishlistError.set(
              this.wishlistState.errorMessage() ||
              'Unable to load your wishlist.'
            );

          }

        });

      return;

    }

    this.updateWishlist();

  }

  private updateWishlist(): void {

    this.wishlistState.toggleItem(
      this.product().id
    )
      .pipe(
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({

        next: () => {

          this.wishlistError.set(null);

        },

        error: () => {

          this.wishlistError.set(
            this.wishlistState.errorMessage() ||
            'Unable to update your wishlist.'
          );

        }

      });

  }

}