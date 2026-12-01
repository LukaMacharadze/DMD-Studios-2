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
  AccountService
} from '../../../core/services/account.service';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  UserProfile,
  UserQueryParams
} from '../../../core/models/account.model';

import {
  UserRole
} from '../../../core/models/auth.model';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './users.html',
  styleUrl: './users.scss'
})
export class Users implements OnInit {

  private readonly accountService =
    inject(AccountService);

  private readonly authService =
    inject(AuthService);

  private readonly destroyRef =
    inject(DestroyRef);

  // ========================================
  // State
  // ========================================

  readonly users = signal<UserProfile[]>([]);

  readonly loading = signal(false);
  readonly loadingDetails = signal(false);
  readonly saving = signal(false);

  readonly error = signal('');
  readonly success = signal('');

  readonly currentUserId = computed(
    () => this.authService.currentUser()?.userId ?? null
  );

  readonly availableRoles: UserRole[] = [
    'Admin',
    'Manager',
    'Customer'
  ];

  // ========================================
  // Filters
  // ========================================

  search = '';

  roleFilter: UserRole | 'all' = 'all';

  statusFilter: 'all' | 'active' | 'inactive' =
    'all';

  lockoutFilter: 'all' | 'locked' | 'unlocked' =
    'all';

  emailFilter: 'all' | 'confirmed' | 'unconfirmed' =
    'all';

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
  // Selected User
  // ========================================

  readonly selectedUser =
    signal<UserProfile | null>(null);

  readonly selectedRoles =
    signal<UserRole[]>([]);

  readonly isOwnAccount = computed(() =>

    this.selectedUser() !== null &&
    this.selectedUser()?.id === this.currentUserId()

  );

  readonly rolesChanged = computed(() => {

    const user = this.selectedUser();

    if (!user) {
      return false;
    }

    const original = [...user.roles].sort();

    const selected = [...this.selectedRoles()].sort();

    return original.join(',') !== selected.join(',');

  });

  // ========================================
  // Lifecycle
  // ========================================

  ngOnInit(): void {

    this.loadUsers();

  }

  // ========================================
  // Load Users
  // ========================================

  loadUsers(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set('');

    const query: UserQueryParams = {

      pageNumber: this.pageNumber(),

      pageSize: this.pageSize(),

      search: this.search.trim() || undefined,

      role: this.roleFilter === 'all'
        ? undefined
        : this.roleFilter,

      isActive: this.statusFilter === 'all'
        ? undefined
        : this.statusFilter === 'active',

      isLockedOut: this.lockoutFilter === 'all'
        ? undefined
        : this.lockoutFilter === 'locked',

      emailConfirmed: this.emailFilter === 'all'
        ? undefined
        : this.emailFilter === 'confirmed',

      sortBy: 'newest'

    };

    this.accountService.getAdminUsers(query)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false))
      )
      .subscribe({

        next: result => {

          this.users.set(result.items);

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

    if (
      this.loading() ||
      this.saving() ||
      this.loadingDetails()
    ) {
      return;
    }

    this.pageNumber.set(1);

    this.loadUsers();

  }

  resetFilters(): void {

    if (
      this.loading() ||
      this.saving() ||
      this.loadingDetails()
    ) {
      return;
    }

    this.search = '';

    this.roleFilter = 'all';

    this.statusFilter = 'all';

    this.lockoutFilter = 'all';

    this.emailFilter = 'all';

    this.pageNumber.set(1);

    this.loadUsers();

  }

  // ========================================
  // Pagination
  // ========================================

  previousPage(): void {

    if (
      !this.hasPreviousPage() ||
      this.loading() ||
      this.saving() ||
      this.loadingDetails()
    ) {
      return;
    }

    this.pageNumber.update(
      page => page - 1
    );

    this.loadUsers();

  }

  nextPage(): void {

    if (
      !this.hasNextPage() ||
      this.loading() ||
      this.saving() ||
      this.loadingDetails()
    ) {
      return;
    }

    this.pageNumber.update(
      page => page + 1
    );

    this.loadUsers();

  }

  changePageSize(size: number): void {

    if (
      this.loading() ||
      this.saving() ||
      this.loadingDetails()
    ) {
      return;
    }

    this.pageSize.set(Number(size));

    this.pageNumber.set(1);

    this.loadUsers();

  }

  // ========================================
  // User Details
  // ========================================

  openUser(user: UserProfile): void {

    if (
      this.loadingDetails() ||
      this.saving() ||
      this.loading()
    ) {
      return;
    }

    this.loadingDetails.set(true);

    this.selectedUser.set(null);
    this.selectedRoles.set([]);

    this.error.set('');
    this.success.set('');

    this.accountService.getAdminUserById(user.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loadingDetails.set(false))
      )
      .subscribe({

        next: result => {

          this.selectedUser.set(result);

          this.selectedRoles.set([
            ...result.roles
          ]);

        },

        error: err => {

          this.error.set(
            this.getErrorMessage(err)
          );

        }

      });

  }

  closeUser(): void {

    if (
      this.saving() ||
      this.loadingDetails()
    ) {
      return;
    }

    this.selectedUser.set(null);

    this.selectedRoles.set([]);

    this.error.set('');

  }

  // ========================================
  // Role Management
  // ========================================

  hasRole(role: UserRole): boolean {

    return this.selectedRoles().includes(role);

  }

  toggleRole(
    role: UserRole,
    checked: boolean
  ): void {

    if (
      this.isOwnAccount() ||
      this.saving() ||
      !this.selectedUser()
    ) {
      return;
    }

    this.selectedRoles.update(roles => {

      if (checked) {

        return roles.includes(role)

          ? roles

          : [...roles, role];

      }

      return roles.filter(
        item => item !== role
      );

    });

  }

  resetRoles(): void {

    const user = this.selectedUser();

    if (!user || this.saving()) {
      return;
    }

    this.selectedRoles.set([
      ...user.roles
    ]);

  }

  saveRoles(): void {

    const user = this.selectedUser();

    if (
      !user ||
      this.saving() ||
      this.loading() ||
      this.isOwnAccount() ||
      !this.rolesChanged()
    ) {
      return;
    }

    this.error.set('');
    this.success.set('');

    const roles = this.selectedRoles();

    if (roles.length === 0) {

      this.error.set(
        'Select at least one role.'
      );

      return;

    }

    const confirmed = confirm(

      `Update roles for "${user.email}" to ${roles.join(', ')}?`

    );

    if (!confirmed) {
      return;
    }

    this.saving.set(true);

    this.accountService.updateUserRoles(
      user.id,
      { roles }
    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: result => {

          this.selectedUser.set(result);

          this.selectedRoles.set([
            ...result.roles
          ]);

          this.loadUsers();

          this.success.set(
            'User roles updated successfully.'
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
  // Account Status
  // ========================================

  toggleUserStatus(): void {

    const user = this.selectedUser();

    if (
      !user ||
      this.saving() ||
      this.loading() ||
      this.isOwnAccount()
    ) {
      return;
    }

    const newStatus = !user.isActive;

    const action = newStatus
      ? 'Activate'
      : 'Deactivate';

    const confirmed = confirm(

      `${action} account "${user.email}"?`

    );

    if (!confirmed) {
      return;
    }

    this.error.set('');
    this.success.set('');

    this.saving.set(true);

    this.accountService.updateUserStatus(
      user.id,
      {
        isActive: newStatus
      }
    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.saving.set(false))
      )
      .subscribe({

        next: result => {

          this.selectedUser.set(result);

          this.selectedRoles.set([
            ...result.roles
          ]);

          this.loadUsers();

          this.success.set(

            result.isActive

              ? 'User account activated successfully.'

              : 'User account deactivated successfully.'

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

  getFullName(user: UserProfile): string {

    return `${user.firstName} ${user.lastName}`
      .trim() || user.email;

  }

  getInitials(user: UserProfile): string {

    const first = user.firstName
      ?.charAt(0) ?? '';

    const last = user.lastName
      ?.charAt(0) ?? '';

    return (
      first + last ||
      user.email.charAt(0)
    ).toUpperCase();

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