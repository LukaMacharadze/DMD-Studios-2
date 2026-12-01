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
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import {
  finalize,
  forkJoin,
  of,
  switchMap,
  map
} from 'rxjs';

import {
  PromotionService
} from '../../../core/services/promotion.service';

import {
  ProductService
} from '../../../core/services/product.service';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  Promotion,
  PromotionProduct,
  PromotionQueryParams,
  PromotionRequest
} from '../../../core/models/promotion.model';

import {
  Product
} from '../../../core/models/product.model';

interface PromotionForm {
  name: string;
  description: string;
  discountPercentage: number | null;
  startDate: string;
  endDate: string;
  bannerUrl: string;
  isActive: boolean;
}

@Component({
  selector: 'app-promotions',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './promotions.html',
  styleUrl: './promotions.scss'
})
export class Promotions implements OnInit {

  private readonly promotionService =
    inject(PromotionService);

  private readonly productService =
    inject(ProductService);

  private readonly authService =
    inject(AuthService);

  private readonly destroyRef =
    inject(DestroyRef);

  // ========================================
  // State
  // ========================================

  readonly promotions = signal<Promotion[]>([]);

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly deleting = signal(false);

  readonly loadingProducts = signal(false);
  readonly managingProducts = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly isAdmin = this.authService.isAdmin;

  readonly busy = computed(() =>

    this.loading() ||
    this.saving() ||
    this.deleting() ||
    this.loadingProducts() ||
    this.managingProducts()

  );

  // ========================================
  // Filters
  // ========================================

  search = '';

  statusFilter:
    'all' |
    'enabled' |
    'disabled' |
    'running' = 'all';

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
  // Form State
  // ========================================

  readonly showForm = signal(false);

  readonly editingId =
    signal<number | null>(null);

  form: PromotionForm = this.createEmptyForm();

  // ========================================
  // Promotion Products
  // ========================================

  readonly selectedPromotion =
    signal<Promotion | null>(null);

  readonly promotionProducts =
    signal<PromotionProduct[]>([]);

  readonly allProducts =
    signal<Product[]>([]);

  readonly selectedProductId =
    signal<number | null>(null);

  readonly productSearch = signal('');

  readonly availableProducts = computed(() => {

    const assignedIds = new Set(

      this.promotionProducts().map(
        item => item.productId
      )

    );

    const search = this.productSearch()
      .trim()
      .toLowerCase();

    return this.allProducts().filter(product => {

      const notAssigned =
        !assignedIds.has(product.id);

      const matchesSearch =
        !search ||
        product.name.toLowerCase().includes(search) ||
        product.sku.toLowerCase().includes(search);

      return notAssigned && matchesSearch;

    });

  });

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadPromotions();

  }

  // ========================================
  // Load Promotions
  // ========================================

  loadPromotions(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set('');

    const query: PromotionQueryParams = {

      pageNumber: this.pageNumber(),

      pageSize: this.pageSize(),

      search: this.search.trim() || undefined,

      isActive:

        this.statusFilter === 'enabled'

          ? true

          : this.statusFilter === 'disabled'

            ? false

            : undefined,

      isCurrentlyActive:

        this.statusFilter === 'running'

          ? true

          : undefined,

      sortBy: 'newest'

    };

    this.promotionService.getAdminPromotions(query)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: result => {

          this.promotions.set(result.items);

          this.pageNumber.set(result.pageNumber);
          this.pageSize.set(result.pageSize);

          this.totalCount.set(result.totalCount);
          this.totalPages.set(result.totalPages);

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
  // Filters
  // ========================================

  applyFilters(): void {

    if (this.busy()) {
      return;
    }

    this.pageNumber.set(1);

    this.loadPromotions();

  }

  resetFilters(): void {

    if (this.busy()) {
      return;
    }

    this.search = '';

    this.statusFilter = 'all';

    this.pageNumber.set(1);

    this.loadPromotions();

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

    this.loadPromotions();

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

    this.loadPromotions();

  }

  changePageSize(size: number): void {

    if (this.busy()) {
      return;
    }

    this.pageSize.set(Number(size));

    this.pageNumber.set(1);

    this.loadPromotions();

  }

  // ========================================
  // Create Promotion
  // ========================================

  openCreate(): void {

    if (this.busy()) {
      return;
    }

    this.closeProducts();

    this.editingId.set(null);

    this.form = this.createEmptyForm();

    this.error.set('');
    this.success.set('');

    this.showForm.set(true);

  }

  // ========================================
  // Edit Promotion
  // ========================================

  openEdit(item: Promotion): void {

    if (this.busy()) {
      return;
    }

    this.closeProducts();

    this.editingId.set(item.id);

    this.form = {

      name: item.name,

      description: item.description ?? '',

      discountPercentage:
        item.discountPercentage,

      startDate:
        this.toLocalDateTime(item.startDate),

      endDate:
        this.toLocalDateTime(item.endDate),

      bannerUrl: item.bannerUrl ?? '',

      isActive: item.isActive

    };

    this.error.set('');
    this.success.set('');

    this.showForm.set(true);

  }

  // ========================================
  // Close Form
  // ========================================

  closeForm(): void {

    if (this.saving()) {
      return;
    }

    this.showForm.set(false);

    this.editingId.set(null);

    this.form = this.createEmptyForm();

    this.error.set('');

  }

  // ========================================
  // Save Promotion
  // ========================================

  save(): void {

    if (
      this.busy() ||
      !this.showForm()
    ) {
      return;
    }

    this.error.set('');
    this.success.set('');

    const name = this.form.name.trim();

    const discount =
      this.form.discountPercentage;

    const startDate =
      new Date(this.form.startDate);

    const endDate =
      new Date(this.form.endDate);

    // ========================================
    // Validation
    // ========================================

    if (!name) {

      this.error.set(
        'Promotion name is required.'
      );

      return;

    }

    if (
      discount === null ||
      !Number.isFinite(discount) ||
      discount <= 0 ||
      discount > 100
    ) {

      this.error.set(
        'Discount must be greater than 0 and no more than 100%.'
      );

      return;

    }

    const roundedDiscount =
      Math.round(discount * 100) / 100;

    if (roundedDiscount <= 0) {

      this.error.set(
        'Minimum discount is 0.01%.'
      );

      return;

    }

    if (
      Number.isNaN(startDate.getTime()) ||
      Number.isNaN(endDate.getTime())
    ) {

      this.error.set(
        'Valid start and end dates are required.'
      );

      return;

    }

    if (endDate <= startDate) {

      this.error.set(
        'End date must be later than start date.'
      );

      return;

    }

    // ========================================
    // Request
    // ========================================

    const request: PromotionRequest = {

      name,

      description:
        this.form.description.trim() || null,

      discountPercentage:
        roundedDiscount,

      startDate:
        startDate.toISOString(),

      endDate:
        endDate.toISOString(),

      bannerUrl:
        this.form.bannerUrl.trim() || null,

      isActive:
        this.form.isActive

    };

    const id = this.editingId();

    const isEditing = id !== null;

    const operation$ = id !== null

      ? this.promotionService.updatePromotion(
          id,
          request
        )

      : this.promotionService.createPromotion(
          request
        );

    this.saving.set(true);

    operation$
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: () => {

          this.showForm.set(false);

          this.editingId.set(null);

          this.form = this.createEmptyForm();

          this.loadPromotions();

          this.success.set(

            isEditing

              ? 'Promotion updated successfully.'

              : 'Promotion created successfully.'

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
  // Delete Promotion
  // ========================================

  deletePromotion(item: Promotion): void {

    if (
      this.busy() ||
      !this.isAdmin()
    ) {
      return;
    }

    const confirmed = confirm(

      `Delete promotion "${item.name}"?`

    );

    if (!confirmed) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.deleting.set(true);

    this.promotionService.deletePromotion(item.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: () => {

          if (this.editingId() === item.id) {

            this.closeForm();

          }

          if (
            this.selectedPromotion()?.id === item.id
          ) {

            this.closeProducts();

          }

          if (
            this.promotions().length === 1 &&
            this.pageNumber() > 1
          ) {

            this.pageNumber.update(
              page => page - 1
            );

          }

          this.loadPromotions();

          this.success.set(
            'Promotion deleted successfully.'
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
  // Load All Available Products
  // ========================================

  private getAllProducts() {

    return this.productService.getAdminProducts({

      pageNumber: 1,

      pageSize: 50,

      sortBy: 'name_asc'

    }).pipe(

      switchMap(firstPage => {

        if (firstPage.totalPages <= 1) {

          return of(firstPage.items);

        }

        const requests = Array.from(

          {
            length: firstPage.totalPages - 1
          },

          (_, index) =>

            this.productService.getAdminProducts({

              pageNumber: index + 2,

              pageSize: firstPage.pageSize,

              sortBy: 'name_asc'

            })

        );

        return forkJoin(requests).pipe(

          map(pages => [

            ...firstPage.items,

            ...pages.flatMap(
              page => page.items
            )

          ])

        );

      })

    );

  }

  // ========================================
  // Open Promotion Products
  // ========================================

  openProducts(item: Promotion): void {

    if (this.busy()) {
      return;
    }

    this.closeForm();

    this.error.set('');
    this.success.set('');

    this.selectedPromotion.set(null);

    this.promotionProducts.set([]);

    this.allProducts.set([]);

    this.selectedProductId.set(null);

    this.productSearch.set('');

    this.loadingProducts.set(true);

    forkJoin({

      promotion:

        this.promotionService
          .getAdminPromotionById(item.id),

      assignedProducts:

        this.promotionService
          .getAdminProducts(item.id),

      allProducts:

        this.getAllProducts()

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.loadingProducts.set(false)
        )
      )
      .subscribe({

        next: result => {

          this.selectedPromotion.set(
            result.promotion
          );

          this.promotionProducts.set(
            result.assignedProducts
          );

          this.allProducts.set(
            result.allProducts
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
  // Close Promotion Products
  // ========================================

  closeProducts(): void {

    if (
      this.managingProducts() ||
      this.loadingProducts()
    ) {
      return;
    }

    this.selectedPromotion.set(null);

    this.promotionProducts.set([]);

    this.allProducts.set([]);

    this.selectedProductId.set(null);

    this.productSearch.set('');

  }

  // ========================================
  // Add Product
  // ========================================

  addProduct(): void {

    const promotion = this.selectedPromotion();

    const productId = this.selectedProductId();

    if (
      this.busy() ||
      !promotion ||
      productId === null
    ) {
      return;
    }

    const product = this.availableProducts().find(
      item => item.id === productId
    );

    if (!product) {

      this.error.set(
        'Select an available product.'
      );

      return;

    }

    this.error.set('');
    this.success.set('');

    this.managingProducts.set(true);

    this.promotionService.addProduct(

      promotion.id,

      { productId }

    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.managingProducts.set(false)
        )
      )
      .subscribe({

        next: () => {

          this.selectedProductId.set(null);

          this.refreshPromotionProducts(
            promotion.id
          );

          this.success.set(
            'Product added to promotion successfully.'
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
  // Remove Product
  // ========================================

  removeProduct(item: PromotionProduct): void {

    const promotion = this.selectedPromotion();

    if (
      this.busy() ||
      !promotion
    ) {
      return;
    }

    const confirmed = confirm(

      `Remove "${item.productName}" from this promotion?`

    );

    if (!confirmed) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.managingProducts.set(true);

    this.promotionService.removeProduct(

      promotion.id,

      item.productId

    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.managingProducts.set(false)
        )
      )
      .subscribe({

        next: () => {

          this.refreshPromotionProducts(
            promotion.id
          );

          this.success.set(
            'Product removed from promotion successfully.'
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
  // Refresh Promotion Products
  // ========================================

  private refreshPromotionProducts(
    promotionId: number
  ): void {

    this.loadingProducts.set(true);

    forkJoin({

      promotion:

        this.promotionService
          .getAdminPromotionById(promotionId),

      products:

        this.promotionService
          .getAdminProducts(promotionId)

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() =>
          this.loadingProducts.set(false)
        )
      )
      .subscribe({

        next: result => {

          this.selectedPromotion.set(
            result.promotion
          );

          this.promotionProducts.set(
            result.products
          );

          this.loadPromotions();

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  // ========================================
  // Promotion Status
  // ========================================

  getPromotionStatus(item: Promotion): string {

    if (!item.isActive) {

      return 'Disabled';

    }

    if (item.isCurrentlyActive) {

      return 'Running';

    }

    const now = Date.now();

    const start =
      new Date(item.startDate).getTime();

    const end =
      new Date(item.endDate).getTime();

    if (now < start) {

      return 'Scheduled';

    }

    if (now > end) {

      return 'Expired';

    }

    return 'Inactive';

  }

  getStatusClass(item: Promotion): string {

    return this.getPromotionStatus(item)
      .toLowerCase();

  }

  // ========================================
  // Date Helpers
  // ========================================

  private toLocalDateTime(value: string): string {

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {

      return '';

    }

    const localDate = new Date(

      date.getTime() -
      date.getTimezoneOffset() * 60000

    );

    return localDate.toISOString().slice(0, 16);

  }

  private createEmptyForm(): PromotionForm {

    const now = new Date();

    const nextWeek = new Date(

      now.getTime() +
      7 * 24 * 60 * 60 * 1000

    );

    return {

      name: '',

      description: '',

      discountPercentage: 10,

      startDate:

        this.toLocalDateTime(
          now.toISOString()
        ),

      endDate:

        this.toLocalDateTime(
          nextWeek.toISOString()
        ),

      bannerUrl: '',

      isActive: true

    };

  }

  // ========================================
  // Error Handling
  // ========================================

  private getErrorMessage(err: any): string {

    const validationErrors = err?.error?.errors;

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