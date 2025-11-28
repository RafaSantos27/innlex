import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { of } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { AuthService } from '../services/auth.service';
import { ToastService } from './../services/toast.service';

export const serverErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const toastService = inject(ToastService);
  const authService = inject(AuthService);
  const router = inject(Router);

  const token = authService.getToken();

  if (token) {
    request = request.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
  }

  return next(request).pipe(
    catchError((error: HttpErrorResponse) => {
      let message: string = '';

      switch (error.status) {
        case 0:
        case 404:
        case 500:
          message = 'Ocorreu uma falha de conexão. Serviço indisponível!';
          break;
        case 400:
          if (error.error.errors !== undefined) {
            message = Object.keys(error.error.errors)
              .map((e) => {
                return error.error.errors[e];
              })
              .join('<br>');
          } else {
            message = 'Ocorreu uma falha!';
          }
          break;
        case 401:
          if (!request.url.includes('/conta/acesso')) {
            message = 'Sua sessão expirou. Realize o acesso!';
            authService.logout();
          }
          break;
        case 403:
          message = 'Não autorizado!';
          router.navigate(['/unauthorized']);
          break;
        default:
          message = 'Ocorreu uma falha!';
          router.navigate(['/error']);
          break;
      }

      if (message != '') toastService.Error(message);

      return of();
    })
  );
};
