import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { Material } from '../models/material.model';

@Injectable({
  providedIn: 'root'
})
export class MaterialService {

  private readonly api = inject(ApiService);

  getAll(): Observable<Material[]> {
    return this.api.get<Material[]>('materials');
  }

  getById(id: number): Observable<Material> {
    return this.api.get<Material>(`materials/${id}`);
  }
}