import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize, forkJoin } from 'rxjs';

import { AccountService } from '../../../core/services/account.service';
import { AuthService } from '../../../core/services/auth.service';

import {
  UserProfile,
  UpdateProfileRequest,
  Address,
  AddressRequest
} from '../../../core/models/account.model';

@Component({
  selector: 'app-account',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink
  ],
  templateUrl: './account.html',
  styleUrl: './account.scss'
})
export class Account implements OnInit {

  // ========================================
  // Services
  // ========================================

  private readonly accountService = inject(AccountService);
  private readonly authService = inject(AuthService);

  // ========================================
  // State
  // ========================================

  readonly profile = signal<UserProfile | null>(null);
  readonly addresses = signal<Address[]>([]);

  readonly isLoading = signal(true);
  readonly isSaving = signal(false);

  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly showAddressForm = signal(false);
  readonly editingAddressId = signal<number | null>(null);

  // ========================================
  // Forms
  // ========================================

  profileForm: UpdateProfileRequest = {
    firstName: '',
    lastName: '',
    phoneNumber: null
  };

  addressForm: AddressRequest = this.createEmptyAddress();

  ngOnInit(): void {
    this.loadAccount();
  }

  // ========================================
  // Load Account
  // ========================================

  loadAccount(): void {

    this.isLoading.set(true);
    this.clearMessages();

    forkJoin({
      profile: this.accountService.getProfile(),
      addresses: this.accountService.getAddresses()
    })
      .pipe(
        finalize(() => this.isLoading.set(false))
      )
      .subscribe({
        next: ({ profile, addresses }) => {

          this.profile.set(profile);
          this.addresses.set(addresses);

          this.authService.updateSessionProfile(profile);

          this.profileForm = {
            firstName: profile.firstName,
            lastName: profile.lastName,
            phoneNumber: profile.phoneNumber
          };

        },
        error: error => this.handleError(error)
      });

  }

  // ========================================
  // Update Profile
  // ========================================

  saveProfile(): void {

    if (this.isSaving()) return;

    this.clearMessages();

    if (
      !this.profileForm.firstName.trim() ||
      !this.profileForm.lastName.trim()
    ) {
      this.errorMessage.set(
        'First name and last name are required.'
      );
      return;
    }

    this.isSaving.set(true);

    const request: UpdateProfileRequest = {
      firstName: this.profileForm.firstName.trim(),
      lastName: this.profileForm.lastName.trim(),
      phoneNumber: this.profileForm.phoneNumber?.trim() || null
    };

    this.accountService.updateProfile(request)
      .pipe(
        finalize(() => this.isSaving.set(false))
      )
      .subscribe({
        next: profile => {

          this.profile.set(profile);

          this.authService.updateSessionProfile(profile);

          this.profileForm = {
            firstName: profile.firstName,
            lastName: profile.lastName,
            phoneNumber: profile.phoneNumber
          };

          this.successMessage.set(
            'Your profile has been updated.'
          );

        },
        error: error => this.handleError(error)
      });

  }

  // ========================================
  // Address Form
  // ========================================

  openAddressForm(): void {

    if (this.isSaving()) return;

    this.clearMessages();

    this.editingAddressId.set(null);
    this.addressForm = this.createEmptyAddress();

    const profile = this.profile();

    if (profile) {

      this.addressForm.recipientName =
        `${profile.firstName} ${profile.lastName}`;

      this.addressForm.phoneNumber =
        profile.phoneNumber || '';

    }

    this.addressForm.isDefault =
      this.addresses().length === 0;

    this.showAddressForm.set(true);

  }

  editAddress(address: Address): void {

    if (this.isSaving()) return;

    this.clearMessages();

    this.editingAddressId.set(address.id);

    this.addressForm = {
      recipientName: address.recipientName,
      phoneNumber: address.phoneNumber,
      country: address.country,
      city: address.city,
      street: address.street,
      buildingNumber: address.buildingNumber,
      apartment: address.apartment,
      postalCode: address.postalCode,
      additionalInfo: address.additionalInfo,
      isDefault: address.isDefault
    };

    this.showAddressForm.set(true);

  }

  cancelAddressForm(): void {

    this.showAddressForm.set(false);
    this.editingAddressId.set(null);
    this.addressForm = this.createEmptyAddress();

  }

  // ========================================
  // Save Address
  // ========================================

  saveAddress(): void {

    if (this.isSaving()) return;

    this.clearMessages();

    const request: AddressRequest = {
      recipientName: this.addressForm.recipientName.trim(),
      phoneNumber: this.addressForm.phoneNumber.trim(),
      country: this.addressForm.country.trim(),
      city: this.addressForm.city.trim(),
      street: this.addressForm.street.trim(),
      buildingNumber: this.addressForm.buildingNumber.trim(),
      apartment: this.addressForm.apartment?.trim() || null,
      postalCode: this.addressForm.postalCode?.trim() || null,
      additionalInfo: this.addressForm.additionalInfo?.trim() || null,
      isDefault: this.addressForm.isDefault
    };

    if (
      !request.recipientName ||
      !request.phoneNumber ||
      !request.country ||
      !request.city ||
      !request.street ||
      !request.buildingNumber
    ) {
      this.errorMessage.set(
        'Please complete all required address fields.'
      );
      return;
    }

    this.isSaving.set(true);

    const id = this.editingAddressId();

    const operation = id === null
      ? this.accountService.createAddress(request)
      : this.accountService.updateAddress(id, request);

    operation
      .pipe(
        finalize(() => this.isSaving.set(false))
      )
      .subscribe({
        next: () => {

          this.cancelAddressForm();

          this.refreshAddresses(
            id === null
              ? 'Address added successfully.'
              : 'Address updated successfully.'
          );

        },
        error: error => this.handleError(error)
      });

  }

  // ========================================
  // Default Address
  // ========================================

  setDefaultAddress(address: Address): void {

    if (this.isSaving() || address.isDefault) return;

    this.clearMessages();
    this.isSaving.set(true);

    this.accountService.setDefaultAddress(address.id)
      .pipe(
        finalize(() => this.isSaving.set(false))
      )
      .subscribe({
        next: () => {

          this.refreshAddresses(
            'Default address updated.'
          );

        },
        error: error => this.handleError(error)
      });

  }

  // ========================================
  // Delete Address
  // ========================================

  deleteAddress(address: Address): void {

    if (this.isSaving()) return;

    const confirmed = window.confirm(
      'Are you sure you want to delete this address?'
    );

    if (!confirmed) return;

    this.clearMessages();
    this.isSaving.set(true);

    this.accountService.deleteAddress(address.id)
      .pipe(
        finalize(() => this.isSaving.set(false))
      )
      .subscribe({
        next: () => {

          if (this.editingAddressId() === address.id) {
            this.cancelAddressForm();
          }

          this.refreshAddresses(
            'Address deleted successfully.'
          );

        },
        error: error => this.handleError(error)
      });

  }

  // ========================================
  // Refresh Addresses
  // ========================================

  private refreshAddresses(message: string): void {

    this.accountService.getAddresses()
      .subscribe({
        next: addresses => {

          this.addresses.set(addresses);
          this.successMessage.set(message);

        },
        error: error => this.handleError(error)
      });

  }

  // ========================================
  // Helpers
  // ========================================

  private createEmptyAddress(): AddressRequest {

    return {
      recipientName: '',
      phoneNumber: '',
      country: 'Georgia',
      city: '',
      street: '',
      buildingNumber: '',
      apartment: null,
      postalCode: null,
      additionalInfo: null,
      isDefault: false
    };

  }

  private clearMessages(): void {

    this.errorMessage.set(null);
    this.successMessage.set(null);

  }

  private handleError(error: any): void {

    const detail = error.error?.detail;

    this.errorMessage.set(
      typeof detail === 'string' && detail.trim()
        ? detail
        : 'Something went wrong. Please try again.'
    );

  }

}