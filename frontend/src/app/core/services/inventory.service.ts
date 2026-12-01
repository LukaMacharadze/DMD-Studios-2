import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Inventory,
  InventoryQueryParams,
  InventoryMovement,
  InventoryMovementQueryParams,
  StockInRequest,
  StockOutRequest,
  StockAdjustmentRequest,
  UpdateMinimumStockRequest
} from '../models/inventory.model';

import {
  PagedResult
} from '../models/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/inventories`;

  // ========================================
  // Inventory
  // ========================================

  getInventories(
    params: InventoryQueryParams = {}
  ): Observable<PagedResult<Inventory>> {

    const query = new URLSearchParams();

    Object.entries(params).forEach(([key, value]) => {

      if (
        value !== undefined &&
        value !== null &&
        value !== ''
      ) {
        query.set(key, String(value));
      }

    });

    const queryString = query.toString();

    const url = queryString
      ? `${this.apiUrl}?${queryString}`
      : this.apiUrl;

    return this.http.get<PagedResult<Inventory>>(url);

  }

  getByProductId(
    productId: number
  ): Observable<Inventory> {

    return this.http.get<Inventory>(
      `${this.apiUrl}/${productId}`
    );

  }

  // ========================================
  // Stock In
  // ========================================

  stockIn(
    productId: number,
    request: StockInRequest
  ): Observable<Inventory> {

    return this.http.post<Inventory>(
      `${this.apiUrl}/${productId}/stock-in`,
      request
    );

  }

  // ========================================
  // Stock Out
  // ========================================

  stockOut(
    productId: number,
    request: StockOutRequest
  ): Observable<Inventory> {

    return this.http.post<Inventory>(
      `${this.apiUrl}/${productId}/stock-out`,
      request
    );

  }

  // ========================================
  // Stock Adjustment
  // ========================================

  adjustStock(
    productId: number,
    request: StockAdjustmentRequest
  ): Observable<Inventory> {

    return this.http.post<Inventory>(
      `${this.apiUrl}/${productId}/adjustment`,
      request
    );

  }

  // ========================================
  // Minimum Stock
  // ========================================

  updateMinimumStock(
    productId: number,
    request: UpdateMinimumStockRequest
  ): Observable<Inventory> {

    return this.http.put<Inventory>(
      `${this.apiUrl}/${productId}/minimum-stock`,
      request
    );

  }

  // ========================================
  // Inventory Movements
  // ========================================

  getMovements(
    params: InventoryMovementQueryParams = {}
  ): Observable<PagedResult<InventoryMovement>> {

    const query = new URLSearchParams();

    Object.entries(params).forEach(([key, value]) => {

      if (
        value !== undefined &&
        value !== null &&
        value !== ''
      ) {
        query.set(key, String(value));
      }

    });

    const queryString = query.toString();

    const url = queryString
      ? `${this.apiUrl}/movements?${queryString}`
      : `${this.apiUrl}/movements`;

    return this.http.get<PagedResult<InventoryMovement>>(
      url
    );

  }

}