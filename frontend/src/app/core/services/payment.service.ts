
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  Payment,
  CreatePaymentRequest
} from '../models/payment.model';

import {
  PagedResult
} from '../models/paged-result.model';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/payments`;

  createPayment(
    request: CreatePaymentRequest
  ): Observable<Payment> {

    return this.http.post<Payment>(
      this.apiUrl,
      request
    );

  }

  getMyPayments(
    pageNumber: number = 1,
    pageSize: number = 12
  ): Observable<PagedResult<Payment>> {

    return this.http.get<PagedResult<Payment>>(
      `${this.apiUrl}/my`,
      {
        params: {
          pageNumber,
          pageSize
        }
      }
    );

  }

  getMyPaymentByOrderId(
    orderId: number
  ): Observable<Payment> {

    return this.http.get<Payment>(
      `${this.apiUrl}/my/order/${orderId}`
    );

  }

}
