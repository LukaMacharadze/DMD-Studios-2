import {
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  input,
  signal
} from '@angular/core';

import {
  DatePipe,
  DecimalPipe
} from '@angular/common';

import { FormsModule } from '@angular/forms';

import {
  Router,
  RouterLink
} from '@angular/router';

import {
  LucideAngularModule,
  Star,
  MessageSquare
} from 'lucide-angular';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  forkJoin,
  finalize
} from 'rxjs';

import {
  Review,
  PublicReview,
  ReviewSummary
} from '../../../../core/models/review.model';

import {
  ReviewService
} from '../../../../core/services/review.service';

import {
  AuthService
} from '../../../../core/services/auth.service';

@Component({
  selector: 'app-product-reviews',
  imports: [
    DatePipe,
    DecimalPipe,
    FormsModule,
    RouterLink,
    LucideAngularModule
  ],
  templateUrl: './product-reviews.html',
  styleUrl: './product-reviews.scss'
})
export class ProductReviews {

  // ========================================
  // Services
  // ========================================

  private readonly reviewService =
    inject(ReviewService);

  private readonly authService =
    inject(AuthService);

  private readonly destroyRef =
    inject(DestroyRef);

  private readonly router =
    inject(Router);

  // ========================================
  // Inputs
  // ========================================

  readonly productId = input.required<number>();

  // ========================================
  // Icons
  // ========================================

  readonly StarIcon = Star;
  readonly MessageSquareIcon = MessageSquare;

  readonly stars = [1, 2, 3, 4, 5];

  // ========================================
  // Authentication
  // ========================================

  readonly isAuthenticated =
    this.authService.isAuthenticated;

  readonly isCustomer =
    this.authService.isCustomer;

  get returnUrl(): string {
    return this.router.url;
  }

  // ========================================
  // Public Reviews State
  // ========================================

  readonly reviews = signal<PublicReview[]>([]);

  readonly summary =
    signal<ReviewSummary | null>(null);

  readonly isLoading = signal(true);

  readonly errorMessage =
    signal<string | null>(null);

  private readonly refreshVersion = signal(0);

  readonly averageRating = computed(
    () => this.summary()?.averageRating ?? 0
  );

  readonly totalReviews = computed(
    () => this.summary()?.totalReviews ?? 0
  );

  readonly hasReviews = computed(
    () => this.totalReviews() > 0
  );

  // ========================================
  // Customer Review State
  // ========================================

  readonly myReview =
    signal<Review | null>(null);

  readonly isMyReviewLoading = signal(false);
  readonly myReviewLoadError = signal(false);

  readonly isFormOpen = signal(false);
  readonly isSubmitting = signal(false);
  readonly isDeleting = signal(false);

  readonly formError =
    signal<string | null>(null);

  readonly formSuccess =
    signal<string | null>(null);

  readonly selectedRating = signal(0);
  readonly hoveredRating = signal(0);

  private readonly myReviewVersion = signal(0);

  comment = '';

  readonly isBusy = computed(() =>

    this.isMyReviewLoading() ||
    this.isSubmitting() ||
    this.isDeleting()

  );

  readonly displayedRating = computed(() =>

    this.hoveredRating() ||
    this.selectedRating()

  );

  readonly canSubmit = computed(() =>

    this.isCustomer() &&
    !this.isBusy() &&
    !this.myReviewLoadError() &&
    this.selectedRating() >= 1 &&
    this.selectedRating() <= 5

  );

  // ========================================
  // Rating Distribution
  // ========================================

  readonly ratingDistribution = computed(() => {

    const summary = this.summary();
    const total = summary?.totalReviews ?? 0;

    const ratings = [
      { rating: 5, count: summary?.fiveStarCount ?? 0 },
      { rating: 4, count: summary?.fourStarCount ?? 0 },
      { rating: 3, count: summary?.threeStarCount ?? 0 },
      { rating: 2, count: summary?.twoStarCount ?? 0 },
      { rating: 1, count: summary?.oneStarCount ?? 0 }
    ];

    return ratings.map(item => ({
      ...item,
      percentage: total > 0
        ? (item.count / total) * 100
        : 0
    }));

  });

  // ========================================
  // API Integration
  // ========================================

  constructor() {

    // Public reviews

    effect(onCleanup => {

      const productId = this.productId();

      this.refreshVersion();

      this.isLoading.set(true);
      this.errorMessage.set(null);
      this.reviews.set([]);
      this.summary.set(null);

      const subscription = forkJoin({

        summary:
          this.reviewService.getProductSummary(productId),

        reviews:
          this.reviewService.getProductReviews(productId)

      })
        .pipe(
          takeUntilDestroyed(this.destroyRef)
        )
        .subscribe({

          next: result => {

            this.summary.set(result.summary);

            this.reviews.set(
              result.reviews.items
            );

            this.isLoading.set(false);

          },

          error: () => {

            this.errorMessage.set(
              'Unable to load customer reviews.'
            );

            this.isLoading.set(false);

          }

        });

      onCleanup(() => subscription.unsubscribe());

    });

    // Current customer's review

    effect(onCleanup => {

      const productId = this.productId();

      const user = this.authService.currentUser();

      const isCustomer = this.isCustomer();

      this.myReviewVersion();

      this.myReview.set(null);
      this.myReviewLoadError.set(false);

      this.isFormOpen.set(false);

      this.formError.set(null);
      this.formSuccess.set(null);

      this.selectedRating.set(0);
      this.hoveredRating.set(0);

      this.comment = '';

      if (!user || !isCustomer) {

        this.isMyReviewLoading.set(false);

        return;

      }

      this.isMyReviewLoading.set(true);

      const subscription =
        this.reviewService.getMyReviews({

          productId,
          pageNumber: 1,
          pageSize: 10

        })
          .pipe(

            takeUntilDestroyed(this.destroyRef),

            finalize(() =>
              this.isMyReviewLoading.set(false)
            )

          )
          .subscribe({

            next: result => {

              const review = result.items.find(
                item => item.productId === productId
              );

              this.myReview.set(review ?? null);

            },

            error: error => {

              this.myReviewLoadError.set(true);

              this.formError.set(
                this.getErrorMessage(error)
              );

            }

          });

      onCleanup(() => subscription.unsubscribe());

    });

  }

  // ========================================
  // Review Form
  // ========================================

  openReviewForm(): void {

    if (
      !this.isCustomer() ||
      this.isBusy() ||
      this.myReviewLoadError()
    ) {

      return;

    }

    this.formError.set(null);
    this.formSuccess.set(null);

    const review = this.myReview();

    this.selectedRating.set(
      review?.rating ?? 0
    );

    this.hoveredRating.set(0);

    this.comment = review?.comment ?? '';

    this.isFormOpen.set(true);

  }

  closeReviewForm(): void {

    if (this.isBusy()) {
      return;
    }

    this.isFormOpen.set(false);
    this.formError.set(null);

    this.selectedRating.set(0);
    this.hoveredRating.set(0);

    this.comment = '';

  }

  // ========================================
  // Rating Selection
  // ========================================

  selectRating(rating: number): void {

    if (
      this.isBusy() ||
      !Number.isInteger(rating) ||
      rating < 1 ||
      rating > 5
    ) {

      return;

    }

    this.selectedRating.set(rating);

  }

  hoverRating(rating: number): void {

    if (!this.isBusy()) {

      this.hoveredRating.set(rating);

    }

  }

  clearHoverRating(): void {

    this.hoveredRating.set(0);

  }

  // ========================================
  // Create / Update Review
  // ========================================

  submitReview(): void {

    if (
      !this.canSubmit() ||
      !this.isFormOpen()
    ) {

      return;

    }

    const productId = this.productId();

    const userId =
      this.authService.currentUser()?.userId;

    const existingReview = this.myReview();

    const rating = this.selectedRating();

    const comment =
      this.comment.trim() || null;

    this.formError.set(null);
    this.formSuccess.set(null);

    this.isSubmitting.set(true);

    const request$ = existingReview

      ? this.reviewService.updateMyReview(
          existingReview.id,
          {
            rating,
            comment
          }
        )

      : this.reviewService.createReview({
          productId,
          rating,
          comment
        });

    request$
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() =>
          this.isSubmitting.set(false)
        )

      )
      .subscribe({

        next: review => {

          if (
            this.productId() !== productId ||
            this.authService.currentUser()?.userId !== userId
          ) {

            return;

          }

          this.myReview.set(review);

          this.isFormOpen.set(false);

          this.selectedRating.set(0);
          this.hoveredRating.set(0);

          this.comment = '';

          this.formSuccess.set(

            review.isApproved

              ? 'Your review has been saved.'

              : 'Your review has been saved and is awaiting moderation.'

          );

          this.refreshPublicReviews();

        },

        error: error => {

          if (
            this.productId() !== productId ||
            this.authService.currentUser()?.userId !== userId
          ) {

            return;

          }

          this.formError.set(
            this.getErrorMessage(error)
          );

        }

      });

  }

  // ========================================
  // Delete Review
  // ========================================

  deleteMyReview(): void {

    const review = this.myReview();

    if (
      !review ||
      !this.isCustomer() ||
      this.isBusy()
    ) {

      return;

    }

    const confirmed = confirm(
      'Are you sure you want to delete your review?'
    );

    if (!confirmed) {
      return;
    }

    const productId = this.productId();

    const userId =
      this.authService.currentUser()?.userId;

    this.formError.set(null);
    this.formSuccess.set(null);

    this.isDeleting.set(true);

    this.reviewService
      .deleteMyReview(review.id)
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() =>
          this.isDeleting.set(false)
        )

      )
      .subscribe({

        next: () => {

          if (
            this.productId() !== productId ||
            this.authService.currentUser()?.userId !== userId
          ) {

            return;

          }

          this.myReview.set(null);

          this.isFormOpen.set(false);

          this.selectedRating.set(0);
          this.hoveredRating.set(0);

          this.comment = '';

          this.formSuccess.set(
            'Your review has been deleted.'
          );

          this.refreshPublicReviews();

        },

        error: error => {

          if (
            this.productId() !== productId ||
            this.authService.currentUser()?.userId !== userId
          ) {

            return;

          }

          this.formError.set(
            this.getErrorMessage(error)
          );

        }

      });

  }

  // ========================================
  // Refresh Reviews
  // ========================================

  refreshPublicReviews(): void {

    this.refreshVersion.update(
      version => version + 1
    );

  }

  retryMyReview(): void {

    if (this.isBusy()) {
      return;
    }

    this.myReviewVersion.update(
      version => version + 1
    );

  }

  // ========================================
  // Rating Helpers
  // ========================================

  isStarFilled(
    star: number,
    rating: number
  ): boolean {

    return star <= Math.round(rating);

  }

  // ========================================
  // Error Handling
  // ========================================

  private getErrorMessage(error: any): string {

    const validationErrors =
      error?.error?.errors;

    if (validationErrors) {

      return Object.values(validationErrors)
        .flat()
        .join(' ');

    }

    if (typeof error?.error === 'string') {

      return error.error;

    }

    return error?.error?.detail
      || error?.error?.message
      || error?.error?.title
      || 'Unable to complete the review request. Please try again.';

  }

}