import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Order,
  CreateOrderRequest,
  OrderQueryParams,
  UpdateOrderStatusRequest
} from '../models/order.model';

import {
  PagedResult
} from '../models/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/orders`;

  // ========================================
  // Customer Orders
  // ========================================

  createOrder(
    request: CreateOrderRequest
  ): Observable<Order> {

    return this.http.post<Order>(
      this.apiUrl,
      request
    );

  }

  getMyOrders(
    pageNumber: number = 1,
    pageSize: number = 12
  ): Observable<PagedResult<Order>> {

    return this.http.get<PagedResult<Order>>(
      `${this.apiUrl}/my`,
      {
        params: {
          pageNumber,
          pageSize
        }
      }
    );

  }

  getMyOrder(
    orderId: number
  ): Observable<Order> {

    return this.http.get<Order>(
      `${this.apiUrl}/my/${orderId}`
    );

  }

  cancelMyOrder(
    orderId: number
  ): Observable<unknown> {

    return this.http.post<unknown>(
      `${this.apiUrl}/my/${orderId}/cancel`,
      {}
    );

  }

  // ========================================
  // Admin Orders
  // ========================================

  getAdminOrders(
    query: OrderQueryParams = {}
  ): Observable<PagedResult<Order>> {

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

    return this.http.get<PagedResult<Order>>(
      this.apiUrl,
      { params }
    );

  }

  getAdminOrderById(
    orderId: number
  ): Observable<Order> {

    return this.http.get<Order>(
      `${this.apiUrl}/${orderId}`
    );

  }

  updateOrderStatus(
    orderId: number,
    request: UpdateOrderStatusRequest
  ): Observable<Order> {

    return this.http.patch<Order>(
      `${this.apiUrl}/${orderId}/status`,
      request
    );

  }

}