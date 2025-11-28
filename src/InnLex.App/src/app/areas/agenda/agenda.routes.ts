import { Routes } from '@angular/router';
import { AgendaComponent } from './components/agenda/agenda.component';

export const AGENDA_ROUTES: Routes = [
  {
    path: '',
    component: AgendaComponent,
    data: { title: 'Agenda' },
  },
];
