import {
  APP_INITIALIZER,
  ApplicationConfig,
  ErrorHandler,
  LOCALE_ID,
} from '@angular/core';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideRouter } from '@angular/router';

import { registerLocaleData } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import ptBr from '@angular/common/locales/pt';
import { provideEnvironmentNgxMask } from 'ngx-mask';
import { MessageService, PrimeNGConfig } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { GlobalErrorHandler } from '../../core/error-handlers/global-error-handler.service';
import { serverErrorInterceptor } from '../../core/error-handlers/server-error.inteceptor';
import { loaderInterceptor } from '../../core/loader/http-interceptor/loader.interceptor';
import { PRIMENG_TRANSLATION } from '../../core/translations/primeng';
import { LayoutService } from '../layout/services/layout.service';
import { ROUTES } from './app.routes';

export function initializeApp(
  layoutService: LayoutService,
  primeConfig: PrimeNGConfig
) {
  return () => {
    layoutService.loadConfig();
    layoutService.loadState();

    primeConfig.setTranslation(PRIMENG_TRANSLATION);
  };
}

registerLocaleData(ptBr);

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(ROUTES),
    provideAnimations(),
    provideHttpClient(
      withInterceptors([serverErrorInterceptor, loaderInterceptor])
    ),
    provideEnvironmentNgxMask(),
    {
      provide: APP_INITIALIZER,
      useFactory: initializeApp,
      deps: [LayoutService, PrimeNGConfig],
      multi: true,
    },
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    {
      provide: ErrorHandler,
      useClass: GlobalErrorHandler,
    },
    ToastModule,
    MessageService,
  ],
};
