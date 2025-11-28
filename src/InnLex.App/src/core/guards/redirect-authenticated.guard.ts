import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const redirectAuthenticatedGuard: CanActivateFn = ():
  | Observable<boolean | UrlTree>
  | Promise<boolean | UrlTree>
  | boolean
  | UrlTree => {
  const router: Router = inject(Router);
  const authService: AuthService = inject(AuthService);

  return new Observable((subscriber) => {
    authService.isAuthenticated().subscribe((data) => {
      if (data) {
        router.navigate(['/']);
      }

      subscriber.next(!data);
    });
  });
};
