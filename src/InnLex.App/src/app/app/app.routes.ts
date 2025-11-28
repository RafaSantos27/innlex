import { ExtraOptions, RouterFeatures, Routes } from '@angular/router';
import { NotfoundComponent } from '../layout/components/notfound/notfound.component';
import { UnauthorizedComponent } from '../layout/components/unauthorized/unauthorized.component';
import { ErrorComponent } from '../layout/components/error/error.component';
import { LayoutComponent } from '../layout/layout.component';
import { LoginComponent } from '../layout/components/login/login.component';
import { authGuard } from '../../core/guards/auth.guard';
import { redirectAuthenticatedGuard } from '../../core/guards/redirect-authenticated.guard';
import { RefreshComponent } from '../../shared/components/refresh/refresh.component';

export const routerOptions: ExtraOptions = {
  scrollPositionRestoration: 'enabled',
  anchorScrolling: 'enabled',
  onSameUrlNavigation: 'reload',
};

export const ROUTES: Routes = [
  {
    path: '',
    canActivate: [authGuard],
    component: LayoutComponent,
    loadChildren: () =>
      import('../areas/areas.routes').then((mod) => mod.AREAS_ROUTES),
  },
  {
    path: 'conta',
    canActivate: [redirectAuthenticatedGuard],
    component: LoginComponent,
    loadChildren: () =>
      import('../areas/conta/conta.routes').then((mod) => mod.CONTAS_ROUTES),
  },
  {
    path: 'notfound',
    component: NotfoundComponent,
    data: { title: '404 - Não Encontrado' },
  },
  {
    path: 'unauthorized',
    component: UnauthorizedComponent,
    data: { title: '401 - Não Autorizado' },
  },
  {
    path: 'unauthorized',
    component: UnauthorizedComponent,
    data: { title: '401 - Não Autorizado' },
  },
  {
    path: 'error',
    component: ErrorComponent,
    data: { title: 'Erro' },
  },
  {
    path: 'refresh',
    component: RefreshComponent,
  },
  { path: '**', redirectTo: '/notfound' },
];
