import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import {
  LucideAngularModule,
  ArrowUpRight,
  ArrowRight
} from 'lucide-angular';

import { CategoryService } from '../../../../core/services/category.service';
import { CategoryTree } from '../../../../core/models/category.model';

@Component({
  selector: 'app-shop-by-category',
  imports: [
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './shop-by-category.html',
  styleUrl: './shop-by-category.scss'
})
export class ShopByCategory implements OnInit {
  private readonly categoryService = inject(CategoryService);

  readonly ArrowIcon = ArrowUpRight;
  readonly ArrowRightIcon = ArrowRight;

  readonly categories = signal<CategoryTree[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal<string | null>(null);

  private readonly categoryImages: Record<string, string> = {
    'living-room':
      'https://images.unsplash.com/photo-1600210492486-724fe5c67fb0?auto=format&fit=crop&w=1000&q=85',

    'bedroom':
      'https://images.unsplash.com/photo-1616594039964-ae9021a400a0?auto=format&fit=crop&w=1000&q=85',

    'dining-room':
      'https://images.unsplash.com/photo-1617806118233-18e1de247200?auto=format&fit=crop&w=1000&q=85',

    'office':
      'https://images.unsplash.com/photo-1497366754035-f200968a6e72?auto=format&fit=crop&w=1000&q=85'
  };

  private readonly fallbackImage =
    'https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?auto=format&fit=crop&w=1000&q=85';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.categoryService.getTree().subscribe({
      next: (categories) => {
        const rootCategories = categories
          .filter(category =>
            category.isActive && category.parentId === null
          )
          .slice(0, 4);

        this.categories.set(rootCategories);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(
          'Unable to load collections. Please try again.'
        );

        this.isLoading.set(false);
      }
    });
  }

  getCategoryImage(category: CategoryTree): string {
    return this.categoryImages[category.slug]
      || this.fallbackImage;
  }

  handleImageError(event: Event): void {
    const image = event.target as HTMLImageElement;

    if (image.src !== this.fallbackImage) {
      image.src = this.fallbackImage;
    }
  }
}