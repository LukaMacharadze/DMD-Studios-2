import {
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  input,
  signal
} from '@angular/core';

import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight
} from 'lucide-angular';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';



import { Product } from '../../../../core/models/product.model';

import { ProductService } from '../../../../core/services/product.service';

import { ProductCard } from '../../../../shared/components/product-card/product-card';

@Component({
  selector: 'app-related-products',
  imports: [
    RouterLink,
    LucideAngularModule,
    ProductCard
  ],
  templateUrl: './related-products.html',
  styleUrl: './related-products.scss'
})
export class RelatedProducts {

  // ========================================
  // Services
  // ========================================

  private readonly productService = inject(ProductService);
  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // Inputs
  // ========================================

  readonly productId = input.required<number>();
  readonly categoryId = input.required<number>();

  // ========================================
  // Icons
  // ========================================

  readonly ArrowUpRightIcon = ArrowUpRight;

  // ========================================
  // Related Products State
  // ========================================

  readonly products = signal<Product[]>([]);

  readonly isLoading = signal(true);

  readonly errorMessage = signal<string | null>(null);

  readonly hasProducts = computed(
    () => this.products().length > 0
  );

  readonly shouldDisplay = computed(
    () =>
      !this.isLoading() &&
      !this.errorMessage() &&
      this.hasProducts()
  );

  // ========================================
  // Reactive Product Loading
  // ========================================

  constructor() {

    effect(onCleanup => {

      const productId = this.productId();
      const categoryId = this.categoryId();

      this.isLoading.set(true);
      this.errorMessage.set(null);
      this.products.set([]);

      const subscription = this.productService
        .getProducts({
          pageNumber: 1,
          pageSize: 5,
          categoryId: categoryId,
          sortBy: 'newest'
        })
        .pipe(
          takeUntilDestroyed(this.destroyRef)
        )
        .subscribe({

          next: result => {

            const relatedProducts = result.items

              .filter(product =>
                product.id !== productId &&
                product.isActive
              )

              .slice(0, 4);

            this.products.set(relatedProducts);
            this.isLoading.set(false);

          },

          error: () => {

            this.products.set([]);

            this.errorMessage.set(
              'Unable to load related products.'
            );

            this.isLoading.set(false);

          }

        });

      onCleanup(() => subscription.unsubscribe());

    });

  }

}