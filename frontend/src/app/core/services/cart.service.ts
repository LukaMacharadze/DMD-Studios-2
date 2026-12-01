import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Cart,
  AddCartItemRequest,
  UpdateCartItemRequest
} from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/cart`;

  // ========================================
  // Get Cart
  // ========================================

  getCart(): Observable<Cart> {

    return this.http.get<Cart>(
      this.apiUrl
    );

  }

  // ========================================
  // Add Item
  // ========================================

  addItem(
    request: AddCartItemRequest
  ): Observable<unknown> {

    return this.http.post<unknown>(
      `${this.apiUrl}/items`,
      request
    );

  }

  // ========================================
  // Update Quantity
  // ========================================

  updateItem(
    itemId: number,
    request: UpdateCartItemRequest
  ): Observable<unknown> {

    return this.http.put<unknown>(
      `${this.apiUrl}/items/${itemId}`,
      request
    );

  }

  // ========================================
  // Remove Item
  // ========================================

  removeItem(itemId: number): Observable<unknown> {

    return this.http.delete<unknown>(
      `${this.apiUrl}/items/${itemId}`
    );

  }

  // ========================================
  // Clear Cart
  // ========================================

  clearCart(): Observable<unknown> {

    return this.http.delete<unknown>(
      this.apiUrl
    );

  }

}