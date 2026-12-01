import { Injectable, inject } from '@angular/core';

import {
  HttpClient,
  HttpParams
} from '@angular/common/http';

import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  UserProfile,
  UpdateProfileRequest,
  Address,
  AddressRequest,
  UserQueryParams,
  UpdateUserStatusRequest,
  UpdateUserRolesRequest
} from '../models/account.model';

import {
  PagedResult
} from '../models/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class AccountService {

  private readonly http = inject(HttpClient);

  private readonly usersUrl =
    `${environment.apiUrl}/users`;

  private readonly addressesUrl =
    `${environment.apiUrl}/addresses`;

  // ========================================
  // Profile
  // ========================================

  getProfile(): Observable<UserProfile> {

    return this.http.get<UserProfile>(
      `${this.usersUrl}/me`
    );

  }

  updateProfile(
    request: UpdateProfileRequest
  ): Observable<UserProfile> {

    return this.http.put<UserProfile>(
      `${this.usersUrl}/me`,
      request
    );

  }

  // ========================================
  // Admin User Management
  // ========================================

  getAdminUsers(
    query: UserQueryParams = {}
  ): Observable<PagedResult<UserProfile>> {

    let params = new HttpParams();

    Object.entries(query).forEach(([key, value]) => {

      if (
        value !== undefined &&
        value !== null &&
        value !== ''
      ) {

        params = params.set(
          key,
          String(value)
        );

      }

    });

    return this.http.get<PagedResult<UserProfile>>(
      this.usersUrl,
      { params }
    );

  }

  getAdminUserById(
    id: string
  ): Observable<UserProfile> {

    return this.http.get<UserProfile>(
      `${this.usersUrl}/${id}`
    );

  }

  updateUserStatus(
    id: string,
    request: UpdateUserStatusRequest
  ): Observable<UserProfile> {

    return this.http.patch<UserProfile>(
      `${this.usersUrl}/${id}/status`,
      request
    );

  }

  updateUserRoles(
    id: string,
    request: UpdateUserRolesRequest
  ): Observable<UserProfile> {

    return this.http.put<UserProfile>(
      `${this.usersUrl}/${id}/roles`,
      request
    );

  }

  // ========================================
  // Addresses
  // ========================================

  getAddresses(): Observable<Address[]> {

    return this.http.get<Address[]>(
      this.addressesUrl
    );

  }

  getAddressById(
    id: number
  ): Observable<Address> {

    return this.http.get<Address>(
      `${this.addressesUrl}/${id}`
    );

  }

  getDefaultAddress(): Observable<Address | null> {

    return this.http.get<Address | null>(
      `${this.addressesUrl}/default`
    );

  }

  createAddress(
    request: AddressRequest
  ): Observable<Address> {

    return this.http.post<Address>(
      this.addressesUrl,
      request
    );

  }

  updateAddress(
    id: number,
    request: AddressRequest
  ): Observable<Address> {

    return this.http.put<Address>(
      `${this.addressesUrl}/${id}`,
      request
    );

  }

  setDefaultAddress(
    id: number
  ): Observable<Address> {

    return this.http.patch<Address>(
      `${this.addressesUrl}/${id}/default`,
      {}
    );

  }

  deleteAddress(
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.addressesUrl}/${id}`
    );

  }

}