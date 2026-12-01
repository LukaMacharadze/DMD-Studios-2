import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { Category, CategoryTree } from '../models/category.model';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private readonly api = inject(ApiService);

  getTree(): Observable<CategoryTree[]> {
    return this.api.get<CategoryTree[]>('categories/tree');
  }

  getById(id: number): Observable<Category> {
    return this.api.get<Category>(`categories/${id}`);
  }

  getBySlug(slug: string): Observable<Category> {
    return this.api.get<Category>(`categories/slug/${slug}`);
  }
}