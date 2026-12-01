import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../services/auth.service';

export const adminOnlyGuard: CanActivateFn = (route, state) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.getToken()) {

    return router.createUrlTree(['/login'], {
      queryParams: {
        returnUrl: state.url
      }
    });

  }

  if (!authService.isAdmin()) {

    return router.createUrlTree(['/admin/dashboard']);

  }

  return true;

};