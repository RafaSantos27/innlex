import { Routes } from '@angular/router';
import { AcessoComponent } from './components/acesso/acesso.component';

export const CONTAS_ROUTES: Routes = [
  {
    path: '',
    redirectTo: 'acesso',
    pathMatch: 'full',
  },
  {
    path: 'acesso',
    component: AcessoComponent,
    data: { title: 'Acesso' },
  },
];
