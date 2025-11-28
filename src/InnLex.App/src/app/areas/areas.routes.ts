import { Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';

export const AREAS_ROUTES: Routes = [
  {
    path: '',
    component: DashboardComponent,
  },
  {
    path: 'agenda',
    loadChildren: () =>
      import('./agenda/agenda.routes').then((mod) => mod.AGENDA_ROUTES),
  },
  {
    path: 'atendimentos',
    loadChildren: () =>
      import('./atendimento/atendimento.routes').then(
        (mod) => mod.ATENDIMENTO_ROUTES
      ),
  },
  {
    path: 'casos-processos',
    loadChildren: () =>
      import('./caso/caso.routes').then((mod) => mod.CASO_ROUTES),
  },
  {
    path: 'financeiro',
    loadChildren: () =>
      import('./financeiro/financeiro.routes').then(
        (mod) => mod.FINANCEIRO_ROUTES
      ),
  },
  {
    path: 'contatos',
    loadChildren: () =>
      import('./pessoa/pessoa.routes').then((mod) => mod.PESSOA_ROUTES),
  },
  {
    path: 'configuracoes',
    loadChildren: () =>
      import('./configuracao/configuracao.routes').then((mod) => mod.CONFIGURACAO_ROUTES),
  },
];
