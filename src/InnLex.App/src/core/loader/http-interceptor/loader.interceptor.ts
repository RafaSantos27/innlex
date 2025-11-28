import {
  HttpInterceptorFn,
  HttpResponse
} from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs/operators';
import { LoaderService } from '../service/loader.service';

export const loaderInterceptor: HttpInterceptorFn = (request, next) => {
  const loaderService = inject(LoaderService);

  loaderService.requestStarted();

  return next(request).pipe(
    tap({
      next: (event) => {
        if (event instanceof HttpResponse) loaderService.requestEnded();
      },
      error: () => loaderService.resetLoader(),
    })
  );
};
