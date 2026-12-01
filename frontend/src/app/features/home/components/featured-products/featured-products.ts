import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight
} from 'lucide-angular';

import { ProductService } from '../../../../core/services/product.service';
import { Product } from '../../../../core/models/product.model';
import { ProductCard } from '../../../../shared/components/product-card/product-card';

@Component({
  selector: 'app-featured-products',
  imports: [
    RouterLink,
    LucideAngularModule,
    ProductCard
  ],
  templateUrl: './featured-products.html',
  styleUrl: './featured-products.scss'
})
export class FeaturedProducts implements OnInit {
  private readonly productService = inject(ProductService);

  readonly ArrowIcon = ArrowUpRight;

  readonly products = signal<Product[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.productService.getFeaturedProducts(4).subscribe({
      next: (response) => {
        this.products.set(response.items);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(
          'Unable to load featured products. Please try again.'
        );

        this.isLoading.set(false);
      }
    });
  }
}