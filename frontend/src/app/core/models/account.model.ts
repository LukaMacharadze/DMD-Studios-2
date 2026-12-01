import { UserRole } from './auth.model';

// ========================================
// User Profile
// ========================================

export interface UserProfile {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string | null;
  emailConfirmed: boolean;
  isActive: boolean;
  isLockedOut: boolean;
  lockoutEnd: string | null;
  createdAt: string;
  roles: UserRole[];
}

export interface UpdateProfileRequest {
  firstName: string;
  lastName: string;
  phoneNumber: string | null;
}

// ========================================
// User Management
// ========================================

export interface UserQueryParams {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  role?: UserRole;
  isActive?: boolean;
  isLockedOut?: boolean;
  emailConfirmed?: boolean;
  fromDate?: string;
  toDate?: string;
  sortBy?: string;
}

export interface UpdateUserStatusRequest {
  isActive: boolean;
}

export interface UpdateUserRolesRequest {
  roles: UserRole[];
}

// ========================================
// Address
// ========================================

export interface Address {
  id: number;
  userId: string;
  recipientName: string;
  phoneNumber: string;
  country: string;
  city: string;
  street: string;
  buildingNumber: string;
  apartment: string | null;
  postalCode: string | null;
  additionalInfo: string | null;
  isDefault: boolean;
  createdAt: string;
  updatedAt: string | null;
}

// ========================================
// Create / Update Address
// ========================================

export interface AddressRequest {
  recipientName: string;
  phoneNumber: string;
  country: string;
  city: string;
  street: string;
  buildingNumber: string;
  apartment: string | null;
  postalCode: string | null;
  additionalInfo: string | null;
  isDefault: boolean;
}