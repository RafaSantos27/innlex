import { inject } from '@angular/core';
import {
  ActivatedRouteSnapshot,
  CanActivateFn,
  Router,
  RouterStateSnapshot,
  UrlTree,
} from '@angular/router';
import { Observable } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (
  _route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot
):
  | Observable<boolean | UrlTree>
  | Promise<boolean | UrlTree>
  | boolean
  | UrlTree => {
  const router: Router = inject(Router);
  const authService: AuthService = inject(AuthService);

  return new Observable((subscriber) => {
    authService.isAuthenticated().subscribe((data) => {
      if (!data) {
        router.navigate(['/conta'], {
          queryParams: {
            return: state.url,
          },
        });
      }

      subscriber.next(data);
    });
  });
};
