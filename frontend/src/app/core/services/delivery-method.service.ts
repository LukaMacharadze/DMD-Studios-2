import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { ApiService } from './api.service';

import {
  DeliveryMethod,
  DeliveryMethodRequest
} from '../models/delivery-method.model';

@Injectable({
  providedIn: 'root'
})
export class DeliveryMethodService {

  private readonly api = inject(ApiService);
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/delivery-methods`;

  // ========================================
  // Public
  // ========================================

  getAll(): Observable<DeliveryMethod[]> {

    return this.api.get<DeliveryMethod[]>(
      'delivery-methods'
    );

  }

  getById(id: number): Observable<DeliveryMethod> {

    return this.api.get<DeliveryMethod>(
      `delivery-methods/${id}`
    );

  }

  // ========================================
  // Admin
  // ========================================

  getAllAdmin(): Observable<DeliveryMethod[]> {

    return this.http.get<DeliveryMethod[]>(
      `${this.apiUrl}/admin`
    );

  }

  getByIdAdmin(id: number): Observable<DeliveryMethod> {

    return this.http.get<DeliveryMethod>(
      `${this.apiUrl}/admin/${id}`
    );

  }

  create(
    request: DeliveryMethodRequest
  ): Observable<DeliveryMethod> {

    return this.http.post<DeliveryMethod>(
      this.apiUrl,
      request
    );

  }

  update(
    id: number,
    request: DeliveryMethodRequest
  ): Observable<DeliveryMethod> {

    return this.http.put<DeliveryMethod>(
      `${this.apiUrl}/${id}`,
      request
    );

  }

  delete(id: number): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );

  }

}