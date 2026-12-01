import { inject } from '@angular/core';
import {
  HttpInterceptorFn,
  HttpErrorResponse
} from '@angular/common/http';

import { catchError, throwError } from 'rxjs';

import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);

  const apiUrl = environment.apiUrl.replace(/\/$/, '');

  // ========================================
  // API Request Validation
  // ========================================

  const isApiRequest =
    req.url === apiUrl ||
    req.url.startsWith(`${apiUrl}/`);

  if (!isApiRequest) {
    return next(req);
  }

  // ========================================
  // Public Authentication Endpoints
  // ========================================

  const isAuthRequest =
    req.url === `${apiUrl}/auth/login` ||
    req.url === `${apiUrl}/auth/register`;

  if (isAuthRequest) {
    return next(req);
  }

  // ========================================
  // JWT Authorization Header
  // ========================================

  const token = authService.getToken();

  const authRequest = token
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      })
    : req;

  // ========================================
  // Unauthorized Response Handling
  // ========================================

  return next(authRequest).pipe(

    catchError((error: HttpErrorResponse) => {

      if (
        error.status === 401 &&
        token &&
        authService.getToken() === token
      ) {
        authService.logout();
      }

      return throwError(() => error);

    })

  );

};