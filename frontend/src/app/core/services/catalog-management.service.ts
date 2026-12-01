import {
  Injectable,
  inject
} from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  CatalogEntity,
  CatalogItem,
  CatalogRequest
} from '../models/catalog-management.model';

@Injectable({
  providedIn: 'root'
})
export class CatalogManagementService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = environment.apiUrl;

  // ========================================
  // Get All
  // ========================================

  getAll(
    entity: CatalogEntity
  ): Observable<CatalogItem[]> {

    return this.http.get<CatalogItem[]>(
      `${this.apiUrl}/${entity}/admin`
    );

  }

  // ========================================
  // Get By ID
  // ========================================

  getById(
    entity: CatalogEntity,
    id: number
  ): Observable<CatalogItem> {

    return this.http.get<CatalogItem>(
      `${this.apiUrl}/${entity}/admin/${id}`
    );

  }

  // ========================================
  // Create
  // ========================================

  create(
    entity: CatalogEntity,
    request: CatalogRequest
  ): Observable<CatalogItem> {

    return this.http.post<CatalogItem>(
      `${this.apiUrl}/${entity}`,
      request
    );

  }

  // ========================================
  // Update
  // ========================================

  update(
    entity: CatalogEntity,
    id: number,
    request: CatalogRequest
  ): Observable<CatalogItem> {

    return this.http.put<CatalogItem>(
      `${this.apiUrl}/${entity}/${id}`,
      request
    );

  }

  // ========================================
  // Delete
  // ========================================

  delete(
    entity: CatalogEntity,
    id: number
  ): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${entity}/${id}`
    );

  }

}