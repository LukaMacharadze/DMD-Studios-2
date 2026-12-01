import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from './api.service';
import { Color } from '../models/color.model';

@Injectable({
  providedIn: 'root'
})
export class ColorService {

  private readonly api = inject(ApiService);

  getAll(): Observable<Color[]> {
    return this.api.get<Color[]>('colors');
  }

  getById(id: number): Observable<Color> {
    return this.api.get<Color>(`colors/${id}`);
  }
}