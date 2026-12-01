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

import { finalize } from 'rxjs';

import {
  DeliveryMethodService
} from '../../../core/services/delivery-method.service';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  DeliveryMethod,
  DeliveryMethodRequest
} from '../../../core/models/delivery-method.model';

interface DeliveryMethodForm {
  name: string;
  description: string;
  price: number | null;
  estimatedMinDays: number | null;
  estimatedMaxDays: number | null;
  isActive: boolean;
}

@Component({
  selector: 'app-delivery-methods',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './delivery-methods.html',
  styleUrl: './delivery-methods.scss'
})
export class DeliveryMethods implements OnInit {

  private readonly deliveryMethodService =
    inject(DeliveryMethodService);

  private readonly authService = inject(AuthService);

  private readonly destroyRef = inject(DestroyRef);

  // ========================================
  // State
  // ========================================

  readonly methods = signal<DeliveryMethod[]>([]);

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly deleting = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly isAdmin = this.authService.isAdmin;

  // ========================================
  // Statistics
  // ========================================

  readonly totalMethods = computed(
    () => this.methods().length
  );

  readonly activeMethods = computed(
    () => this.methods().filter(
      item => item.isActive
    ).length
  );

  readonly inactiveMethods = computed(
    () => this.methods().filter(
      item => !item.isActive
    ).length
  );

  // ========================================
  // Filters
  // ========================================

  readonly search = signal('');

  readonly statusFilter = signal<
    'all' | 'active' | 'inactive'
  >('all');

  readonly filteredMethods = computed(() => {

    const search = this.search()
      .trim()
      .toLowerCase();

    const status = this.statusFilter();

    return this.methods().filter(item => {

      const matchesSearch =
        !search ||
        item.name.toLowerCase().includes(search) ||
        (item.description ?? '')
          .toLowerCase()
          .includes(search);

      const matchesStatus =
        status === 'all' ||
        (status === 'active' && item.isActive) ||
        (status === 'inactive' && !item.isActive);

      return matchesSearch && matchesStatus;

    });

  });

  // ========================================
  // Form State
  // ========================================

  readonly showForm = signal(false);

  readonly editingId = signal<number | null>(null);

  form: DeliveryMethodForm = this.createEmptyForm();

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadMethods();

  }

  // ========================================
  // Load Delivery Methods
  // ========================================

  loadMethods(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.deliveryMethodService.getAllAdmin()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: result => {

          this.methods.set(result);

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

  resetFilters(): void {

    this.search.set('');
    this.statusFilter.set('all');

  }

  // ========================================
  // Create Form
  // ========================================

  openCreate(): void {

    if (
      this.saving() ||
      this.deleting() ||
      this.loading()
    ) {
      return;
    }

    this.editingId.set(null);

    this.form = this.createEmptyForm();

    this.error.set('');
    this.success.set('');

    this.showForm.set(true);

  }

  // ========================================
  // Edit Form
  // ========================================

  openEdit(item: DeliveryMethod): void {

    if (
      this.saving() ||
      this.deleting() ||
      this.loading()
    ) {
      return;
    }

    this.editingId.set(item.id);

    this.form = {

      name: item.name,

      description: item.description ?? '',

      price: item.price,

      estimatedMinDays: item.estimatedMinDays,

      estimatedMaxDays: item.estimatedMaxDays,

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
  // Save Delivery Method
  // ========================================

  save(): void {

    if (
      !this.showForm() ||
      this.saving() ||
      this.deleting() ||
      this.loading()
    ) {
      return;
    }

    this.error.set('');
    this.success.set('');

    const name = this.form.name.trim();

    const description =
      this.form.description.trim();

    const price = this.form.price;

    const minDays = this.form.estimatedMinDays;

    const maxDays = this.form.estimatedMaxDays;

    // ========================================
    // Validation
    // ========================================

    if (!name) {

      this.error.set(
        'Delivery method name is required.'
      );

      return;

    }

    if (
      price === null ||
      !Number.isFinite(price) ||
      price < 0
    ) {

      this.error.set(
        'Price must be a valid non-negative number.'
      );

      return;

    }

    if (
      minDays === null ||
      !Number.isInteger(minDays) ||
      minDays < 0
    ) {

      this.error.set(
        'Minimum delivery days must be a non-negative whole number.'
      );

      return;

    }

    if (
      maxDays === null ||
      !Number.isInteger(maxDays) ||
      maxDays < 0
    ) {

      this.error.set(
        'Maximum delivery days must be a non-negative whole number.'
      );

      return;

    }

    if (maxDays < minDays) {

      this.error.set(
        'Maximum delivery days cannot be less than minimum delivery days.'
      );

      return;

    }

    const duplicate = this.methods().some(item =>

      item.id !== this.editingId() &&

      item.name.trim().toLowerCase() ===
        name.toLowerCase()

    );

    if (duplicate) {

      this.error.set(
        'A delivery method with this name already exists.'
      );

      return;

    }

    // ========================================
    // Request
    // ========================================

    const request: DeliveryMethodRequest = {

      name,

      description: description || null,

      price: Math.round(price * 100) / 100,

      estimatedMinDays: minDays,

      estimatedMaxDays: maxDays,

      isActive: this.form.isActive

    };

    const id = this.editingId();

    const isEditing = id !== null;

    const operation$ = id !== null

      ? this.deliveryMethodService.update(
          id,
          request
        )

      : this.deliveryMethodService.create(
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

          this.loadMethods();

          this.success.set(

            isEditing

              ? 'Delivery method updated successfully.'

              : 'Delivery method created successfully.'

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
  // Delete Delivery Method
  // ========================================

  deleteMethod(item: DeliveryMethod): void {

    if (
      !this.isAdmin() ||
      this.deleting() ||
      this.saving() ||
      this.loading()
    ) {
      return;
    }

    const confirmed = confirm(

      `Delete delivery method "${item.name}"?`

    );

    if (!confirmed) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.deleting.set(true);

    this.deliveryMethodService.delete(item.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deleting.set(false))
      )
      .subscribe({

        next: () => {

          if (this.editingId() === item.id) {

            this.closeForm();

          }

          this.loadMethods();

          this.success.set(
            'Delivery method deleted successfully.'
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
  // Helpers
  // ========================================

  getDeliveryTime(item: DeliveryMethod): string {

    const min = item.estimatedMinDays;

    const max = item.estimatedMaxDays;

    if (min === 0 && max === 0) {

      return 'Same day';

    }

    if (min === max) {

      return min === 1

        ? '1 day'

        : `${min} days`;

    }

    return `${min}–${max} days`;

  }

  private createEmptyForm(): DeliveryMethodForm {

    return {

      name: '',

      description: '',

      price: 0,

      estimatedMinDays: 1,

      estimatedMaxDays: 3,

      isActive: true

    };

  }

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