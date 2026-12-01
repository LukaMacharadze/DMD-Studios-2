import { Injectable, inject } from '@angular/core';

import {
  HttpClient,
  HttpParams
} from '@angular/common/http';

import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Promotion,
  PromotionProduct,
  ProductDiscount,
  PromotionQueryParams,
  PromotionRequest,
  AddPromotionProductRequest
} from '../models/promotion.model';

import {
  PagedResult
} from '../models/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class PromotionService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/promotions`;

  // ========================================
  // Public Promotions
  // ========================================

  getPromotions(
    query: PromotionQueryParams = {}
  ): Observable<PagedResult<Promotion>> {

    return this.http.get<PagedResult<Promotion>>(
      this.apiUrl,
      {
        params: this.buildParams(query)
      }
    );

  }

  getById(id: number): Observable<Promotion> {

    return this.http.get<Promotion>(
      `${this.apiUrl}/${id}`
    );

  }

  getProducts(
    id: number
  ): Observable<PromotionProduct[]> {

    return this.http.get<PromotionProduct[]>(
      `${this.apiUrl}/${id}/products`
    );

  }

  // ========================================
  // Admin Promotions
  // ========================================

  getAdminPromotions(
    query: PromotionQueryParams = {}
  ): Observable<PagedResult<Promotion>> {

    return this.http.get<PagedResult<Promotion>>(
      `${this.apiUrl}/admin`,
      {
        params: this.buildParams(query)
      }
    );

  }

  getAdminPromotionById(
    id: number
  ): Observable<Promotion> {

    return this.http.get<Promotion>(
      `${this.apiUrl}/admin/${id}`
    );

  }

  getAdminProducts(
    id: number
  ): Observable<PromotionProduct[]> {

    return this.http.get<PromotionProduct[]>(
      `${this.apiUrl}/admin/${id}/products`
    );

  }

  getProductDiscount(
    productId: number
  ): Observable<ProductDiscount> {

    return this.http.get<ProductDiscount>(
      `${this.apiUrl}/admin/product/${productId}/discount`
    );

  }

  // ========================================
  // Create / Update / Delete
  // ========================================

  createPromotion(
    request: PromotionRequest
  ): Observable<Promotion> {

    return this.http.post<Promotion>(
      this.apiUrl,
      request
    );

  }

  updatePromotion(
    id: number,
    request: PromotionRequest
  ): Observable<Promotion> {

    return this.http.put<Promotion>(
      `${this.apiUrl}/${id}`,
      request
    );

  }

  deletePromotion(
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );

  }

  // ========================================
  // Promotion Products
  // ========================================

  addProduct(
    promotionId: number,
    request: AddPromotionProductRequest
  ): Observable<PromotionProduct> {

    return this.http.post<PromotionProduct>(
      `${this.apiUrl}/${promotionId}/products`,
      request
    );

  }

  removeProduct(
    promotionId: number,
    productId: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${promotionId}/products/${productId}`
    );

  }

  // ========================================
  // Helpers
  // ========================================

  private buildParams(
    query: PromotionQueryParams
  ): HttpParams {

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

    return params;

  }

}