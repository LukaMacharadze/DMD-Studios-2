import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { ApiService } from './api.service';

import {
  Review,
  PublicReview,
  ReviewSummary,
  ReviewQueryParams,
  CreateReviewRequest,
  UpdateReviewRequest,
  UpdateReviewApprovalRequest
} from '../models/review.model';

import { PagedResult } from '../models/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class ReviewService {

  private readonly api = inject(ApiService);
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/reviews`;

  // ========================================
  // Public Reviews
  // ========================================

  getProductReviews(
    productId: number,
    pageNumber: number = 1,
    pageSize: number = 10
  ): Observable<PagedResult<PublicReview>> {

    return this.api.get<PagedResult<PublicReview>>(
      `reviews/product/${productId}?pageNumber=${pageNumber}&pageSize=${pageSize}`
    );

  }

  getProductSummary(
    productId: number
  ): Observable<ReviewSummary> {

    return this.api.get<ReviewSummary>(
      `reviews/product/${productId}/summary`
    );

  }

  // ========================================
  // Customer Reviews
  // ========================================

  getMyReviews(
    query: ReviewQueryParams = {}
  ): Observable<PagedResult<Review>> {

    return this.http.get<PagedResult<Review>>(
      `${this.apiUrl}/my`,
      {
        params: this.buildParams(query)
      }
    );

  }

  getMyReviewById(
    id: number
  ): Observable<Review> {

    return this.http.get<Review>(
      `${this.apiUrl}/my/${id}`
    );

  }

  createReview(
    request: CreateReviewRequest
  ): Observable<Review> {

    return this.http.post<Review>(
      this.apiUrl,
      request
    );

  }

  updateMyReview(
    id: number,
    request: UpdateReviewRequest
  ): Observable<Review> {

    return this.http.put<Review>(
      `${this.apiUrl}/my/${id}`,
      request
    );

  }

  deleteMyReview(
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/my/${id}`
    );

  }

  // ========================================
  // Admin Reviews
  // ========================================

  getAdminReviews(
    query: ReviewQueryParams = {}
  ): Observable<PagedResult<Review>> {

    return this.http.get<PagedResult<Review>>(
      `${this.apiUrl}/admin`,
      {
        params: this.buildParams(query)
      }
    );

  }

  getAdminReviewById(
    id: number
  ): Observable<Review> {

    return this.http.get<Review>(
      `${this.apiUrl}/admin/${id}`
    );

  }

  updateReviewApproval(
    id: number,
    request: UpdateReviewApprovalRequest
  ): Observable<Review> {

    return this.http.patch<Review>(
      `${this.apiUrl}/admin/${id}/approval`,
      request
    );

  }

  deleteReview(
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/admin/${id}`
    );

  }

  // ========================================
  // Helpers
  // ========================================

  private buildParams(
    query: ReviewQueryParams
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