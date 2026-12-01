import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../services/auth.service';

export const customerGuard: CanActivateFn = (route, state) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.getToken()) {

    return router.createUrlTree(['/login'], {
      queryParams: {
        returnUrl: state.url
      }
    });

  }

  if (!authService.isCustomer()) {

    return router.createUrlTree(['/']);

  }

  return true;

};