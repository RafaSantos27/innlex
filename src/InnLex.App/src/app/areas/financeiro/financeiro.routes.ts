import { Routes } from '@angular/router';
import { FinanceirosComponent } from './components/financeiros/financeiros.component';

export const FINANCEIRO_ROUTES: Routes = [
  {
    path: '',
    component: FinanceirosComponent,
    data: { title: 'Financeiro' },
  },
];
