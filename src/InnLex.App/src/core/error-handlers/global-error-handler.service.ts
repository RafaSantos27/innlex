import { ErrorHandler, Injectable, NgZone, inject } from '@angular/core';
import { Router } from '@angular/router';

import { ToastService } from '../services/toast.service';

@Injectable()
export class GlobalErrorHandler extends ErrorHandler {
  private toastService = inject(ToastService);

  constructor(private router: Router, private ngZone: NgZone) {
    super();
  }

  override handleError(error: Error) {
    console.log(error);

    this.ngZone.run(() =>
      this.router.navigate(['error'])
    );
  }
}
