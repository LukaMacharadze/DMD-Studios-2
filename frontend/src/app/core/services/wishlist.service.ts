import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { Wishlist } from '../models/wishlist.model';

@Injectable({
  providedIn: 'root'
})
export class WishlistService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/wishlist`;

  // ========================================
  // Get Wishlist
  // ========================================

  getWishlist(): Observable<Wishlist> {

    return this.http.get<Wishlist>(
      this.apiUrl
    );

  }

  // ========================================
  // Add Item
  // ========================================

  addItem(productId: number): Observable<Wishlist> {

    return this.http.post<Wishlist>(
      `${this.apiUrl}/${productId}`,
      {}
    );

  }

  // ========================================
  // Remove Item
  // ========================================

  removeItem(productId: number): Observable<Wishlist> {

    return this.http.delete<Wishlist>(
      `${this.apiUrl}/${productId}`
    );

  }

  // ========================================
  // Clear Wishlist
  // ========================================

  clearWishlist(): Observable<void> {

    return this.http.delete<void>(
      this.apiUrl
    );

  }

  // ========================================
  // Check Product
  // ========================================

  isProductInWishlist(
    productId: number
  ): Observable<boolean> {

    return this.http.get<boolean>(
      `${this.apiUrl}/check/${productId}`
    );

  }

}