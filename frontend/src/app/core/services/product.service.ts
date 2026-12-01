import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { ApiService } from './api.service';

import {
  Product,
  ProductQueryParams,
  ProductRequest,
  ProductImage,
  ProductSpecification,
  UploadProductImageRequest,
  UpdateProductImageRequest,
  ProductSpecificationRequest
} from '../models/product.model';

import { PagedResult } from '../models/paged-result.model';
import { ProductAvailability } from '../models/product-availability.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private readonly api = inject(ApiService);
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/products`;

  // ========================================
  // Public Products
  // ========================================

  getProducts(
    params: ProductQueryParams = {}
  ): Observable<PagedResult<Product>> {

    return this.api.get<PagedResult<Product>>(
      this.buildEndpoint('products', params)
    );

  }

  getFeaturedProducts(
    pageSize: number = 4
  ): Observable<PagedResult<Product>> {

    return this.getProducts({
      pageNumber: 1,
      pageSize,
      isFeatured: true,
      sortBy: 'newest'
    });

  }

  getById(id: number): Observable<Product> {

    return this.api.get<Product>(
      `products/${id}`
    );

  }

  getBySlug(slug: string): Observable<Product> {

    return this.api.get<Product>(
      `products/slug/${encodeURIComponent(slug)}`
    );

  }

  getAvailability(
    productId: number
  ): Observable<ProductAvailability> {

    return this.api.get<ProductAvailability>(
      `products/${productId}/availability`
    );

  }

  // ========================================
  // Admin Products
  // ========================================

  getAdminProducts(
    params: ProductQueryParams = {}
  ): Observable<PagedResult<Product>> {

    return this.api.get<PagedResult<Product>>(
      this.buildEndpoint('products/admin', params)
    );

  }

  getAdminProductById(
    id: number
  ): Observable<Product> {

    return this.api.get<Product>(
      `products/admin/${id}`
    );

  }

  createProduct(
    request: ProductRequest
  ): Observable<Product> {

    return this.http.post<Product>(
      this.apiUrl,
      request
    );

  }

  updateProduct(
    id: number,
    request: ProductRequest
  ): Observable<Product> {

    return this.http.put<Product>(
      `${this.apiUrl}/${id}`,
      request
    );

  }

  deleteProduct(
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );

  }

  // ========================================
  // Product Images
  // ========================================

  getAdminImages(
    productId: number
  ): Observable<ProductImage[]> {

    return this.http.get<ProductImage[]>(
      `${this.apiUrl}/${productId}/images/admin`
    );

  }

  uploadImage(
    productId: number,
    request: UploadProductImageRequest
  ): Observable<ProductImage> {

    const formData = new FormData();

    formData.append(
      'file',
      request.file
    );

    formData.append(
      'altText',
      request.altText ?? ''
    );

    formData.append(
      'isPrimary',
      String(request.isPrimary)
    );

    formData.append(
      'sortOrder',
      String(request.sortOrder)
    );

    return this.http.post<ProductImage>(
      `${this.apiUrl}/${productId}/images`,
      formData
    );

  }

  updateImage(
    productId: number,
    imageId: number,
    request: UpdateProductImageRequest
  ): Observable<ProductImage> {

    return this.http.put<ProductImage>(
      `${this.apiUrl}/${productId}/images/${imageId}`,
      request
    );

  }

  setPrimaryImage(
    productId: number,
    imageId: number
  ): Observable<ProductImage> {

    return this.http.patch<ProductImage>(
      `${this.apiUrl}/${productId}/images/${imageId}/primary`,
      {}
    );

  }

  deleteImage(
    productId: number,
    imageId: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${productId}/images/${imageId}`
    );

  }

  // ========================================
  // Product Specifications
  // ========================================

  getAdminSpecifications(
    productId: number
  ): Observable<ProductSpecification[]> {

    return this.http.get<ProductSpecification[]>(
      `${this.apiUrl}/${productId}/specifications/admin`
    );

  }

  createSpecification(
    productId: number,
    request: ProductSpecificationRequest
  ): Observable<ProductSpecification> {

    return this.http.post<ProductSpecification>(
      `${this.apiUrl}/${productId}/specifications`,
      request
    );

  }

  updateSpecification(
    productId: number,
    specificationId: number,
    request: ProductSpecificationRequest
  ): Observable<ProductSpecification> {

    return this.http.put<ProductSpecification>(
      `${this.apiUrl}/${productId}/specifications/${specificationId}`,
      request
    );

  }

  deleteSpecification(
    productId: number,
    specificationId: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${productId}/specifications/${specificationId}`
    );

  }

  // ========================================
  // Helpers
  // ========================================

  private buildEndpoint(
    endpoint: string,
    params: ProductQueryParams
  ): string {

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

    return queryString
      ? `${endpoint}?${queryString}`
      : endpoint;

  }

}