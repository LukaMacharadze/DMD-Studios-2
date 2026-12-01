import {
  Component,
  OnInit,
  inject,
  signal,
  computed,
  DestroyRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  finalize,
  forkJoin
} from 'rxjs';

import {
  ReviewService
} from '../../../core/services/review.service';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  Review,
  ReviewQueryParams
} from '../../../core/models/review.model';

@Component({
  selector: 'app-reviews',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './reviews.html',
  styleUrl: './reviews.scss'
})
export class Reviews implements OnInit {

  private readonly reviewService =
    inject(ReviewService);

  private readonly authService =
    inject(AuthService);

  private readonly destroyRef =
    inject(DestroyRef);

  // ========================================
  // State
  // ========================================

  readonly reviews = signal<Review[]>([]);

  readonly loading = signal(false);
  readonly loadingStats = signal(false);
  readonly loadingDetails = signal(false);

  readonly updating = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly isAdmin = this.authService.isAdmin;

  readonly busy = computed(() =>

    this.loading() ||
    this.loadingStats() ||
    this.loadingDetails() ||
    this.updating() ||
    this.deleting()

  );

  // ========================================
  // Statistics
  // ========================================

  readonly totalReviews = signal(0);

  readonly approvedReviews = signal(0);

  readonly pendingReviews = signal(0);

  // ========================================
  // Filters
  // ========================================

  search = '';

  ratingFilter: number | null = null;

  approvalFilter:
    'all' |
    'approved' |
    'pending' = 'all';

  readonly ratings = [1, 2, 3, 4, 5];

  readonly stars = [1, 2, 3, 4, 5];

  // ========================================
  // Pagination
  // ========================================

  readonly pageNumber = signal(1);

  readonly pageSize = signal(10);

  readonly totalCount = signal(0);

  readonly totalPages = signal(0);

  readonly hasPreviousPage = signal(false);

  readonly hasNextPage = signal(false);

  readonly showingFrom = computed(() => {

    if (this.totalCount() === 0) {

      return 0;

    }

    return (
      (this.pageNumber() - 1) *
      this.pageSize()
    ) + 1;

  });

  readonly showingTo = computed(() =>

    Math.min(
      this.pageNumber() * this.pageSize(),
      this.totalCount()
    )

  );

  // ========================================
  // Review Details
  // ========================================

  readonly selectedReview =
    signal<Review | null>(null);

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadReviews();

    this.loadStatistics();

  }

  // ========================================
  // Load Reviews
  // ========================================

  loadReviews(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);

    const query: ReviewQueryParams = {

      pageNumber: this.pageNumber(),

      pageSize: this.pageSize(),

      search:
        this.search.trim() || undefined,

      rating:
        this.ratingFilter ?? undefined,

      isApproved:

        this.approvalFilter === 'approved'

          ? true

          : this.approvalFilter === 'pending'

            ? false

            : undefined,

      sortBy: 'newest'

    };

    this.reviewService.getAdminReviews(query)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: result => {

          this.reviews.set(result.items);

          this.pageNumber.set(
            result.pageNumber
          );

          this.pageSize.set(
            result.pageSize
          );

          this.totalCount.set(
            result.totalCount
          );

          this.totalPages.set(
            result.totalPages
          );

          this.hasPreviousPage.set(
            result.hasPreviousPage
          );

          this.hasNextPage.set(
            result.hasNextPage
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Load Statistics
  // ========================================

  loadStatistics(): void {

    if (this.loadingStats()) {
      return;
    }

    this.loadingStats.set(true);

    forkJoin({

      all:

        this.reviewService.getAdminReviews({

          pageNumber: 1,

          pageSize: 1

        }),

      approved:

        this.reviewService.getAdminReviews({

          pageNumber: 1,

          pageSize: 1,

          isApproved: true

        }),

      pending:

        this.reviewService.getAdminReviews({

          pageNumber: 1,

          pageSize: 1,

          isApproved: false

        })

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.loadingStats.set(false)
        )
      )
      .subscribe({

        next: result => {

          this.totalReviews.set(
            result.all.totalCount
          );

          this.approvedReviews.set(
            result.approved.totalCount
          );

          this.pendingReviews.set(
            result.pending.totalCount
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Refresh
  // ========================================

  refresh(): void {

    if (this.busy()) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.loadReviews();

    this.loadStatistics();

  }

  // ========================================
  // Filters
  // ========================================

  applyFilters(): void {

    if (this.busy()) {
      return;
    }

    this.error.set('');

    this.pageNumber.set(1);

    this.loadReviews();

  }

  resetFilters(): void {

    if (this.busy()) {
      return;
    }

    this.search = '';

    this.ratingFilter = null;

    this.approvalFilter = 'all';

    this.pageNumber.set(1);

    this.error.set('');

    this.loadReviews();

  }

  // ========================================
  // Pagination
  // ========================================

  previousPage(): void {

    if (
      this.busy() ||
      !this.hasPreviousPage()
    ) {

      return;

    }

    this.pageNumber.update(
      page => page - 1
    );

    this.loadReviews();

  }

  nextPage(): void {

    if (
      this.busy() ||
      !this.hasNextPage()
    ) {

      return;

    }

    this.pageNumber.update(
      page => page + 1
    );

    this.loadReviews();

  }

  changePageSize(size: number): void {

    if (this.busy()) {
      return;
    }

    this.pageSize.set(Number(size));

    this.pageNumber.set(1);

    this.loadReviews();

  }

  // ========================================
  // Review Details
  // ========================================

  openDetails(item: Review): void {

    if (this.busy()) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.selectedReview.set(null);

    this.loadingDetails.set(true);

    this.reviewService
      .getAdminReviewById(item.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.loadingDetails.set(false)
        )
      )
      .subscribe({

        next: result => {

          this.selectedReview.set(result);

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  closeDetails(): void {

    if (this.busy()) {
      return;
    }

    this.selectedReview.set(null);

  }

  // ========================================
  // Approve / Unapprove Review
  // ========================================

  toggleApproval(item: Review): void {

    if (this.busy()) {
      return;
    }

    const isApproved = !item.isApproved;

    const action = isApproved

      ? 'Approve'

      : 'Unapprove';

    const confirmed = confirm(

      `${action} review by "${item.userName}"?`

    );

    if (!confirmed) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.updating.set(true);

    this.reviewService.updateReviewApproval(

      item.id,

      { isApproved }

    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.updating.set(false)
        )
      )
      .subscribe({

        next: result => {

          if (
            this.selectedReview()?.id === item.id
          ) {

            this.selectedReview.set(result);

          }

          // Move to previous page if the last
          // review no longer matches the filter.

          const removedFromFilter =

            (
              this.approvalFilter === 'approved' &&
              !isApproved
            ) ||

            (
              this.approvalFilter === 'pending' &&
              isApproved
            );

          if (
            removedFromFilter &&
            this.reviews().length === 1 &&
            this.pageNumber() > 1
          ) {

            this.pageNumber.update(
              page => page - 1
            );

          }

          this.loadReviews();

          this.loadStatistics();

          this.success.set(

            isApproved

              ? 'Review approved successfully.'

              : 'Review approval removed successfully.'

          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Delete Review
  // ========================================

  deleteReview(item: Review): void {

    if (
      this.busy() ||
      !this.isAdmin()
    ) {

      return;

    }

    const confirmed = confirm(

      `Delete review by "${item.userName}"? ` +
      'This action cannot be undone.'

    );

    if (!confirmed) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.deleting.set(true);

    this.reviewService.deleteReview(item.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.deleting.set(false)
        )
      )
      .subscribe({

        next: () => {

          if (
            this.selectedReview()?.id === item.id
          ) {

            this.selectedReview.set(null);

          }

          if (
            this.reviews().length === 1 &&
            this.pageNumber() > 1
          ) {

            this.pageNumber.update(
              page => page - 1
            );

          }

          this.loadReviews();

          this.loadStatistics();

          this.success.set(
            'Review deleted successfully.'
          );

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Error Handling
  // ========================================

  private getErrorMessage(err: any): string {

    const validationErrors =
      err?.error?.errors;

    if (validationErrors) {

      return Object.values(validationErrors)
        .flat()
        .join(' ');

    }

    if (typeof err?.error === 'string') {

      return err.error;

    }

    return err?.error?.detail
      || err?.error?.message
      || err?.error?.title
      || 'Something went wrong. Please try again.';

  }

}