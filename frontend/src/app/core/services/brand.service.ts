import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { Brand } from '../models/brand.model';

@Injectable({
  providedIn: 'root'
})
export class BrandService {

  private readonly api = inject(ApiService);

  getAll(): Observable<Brand[]> {
    return this.api.get<Brand[]>('brands');
  }

  getById(id: number): Observable<Brand> {
    return this.api.get<Brand>(`brands/${id}`);
  }

  getBySlug(slug: string): Observable<Brand> {
    return this.api.get<Brand>(`brands/slug/${slug}`);
  }
}