import { Routes } from '@angular/router';
import { AtendimentosComponent } from './components/atendimentos/atendimentos.component';
import { FormActionEnum } from '../../../core/enums/form-action.enum';
import { atendimentoFormResolver } from './components/atendimento-form/atendimento-form.resolver';
import { AtendimentoFormComponent } from './components/atendimento-form/atendimento-form.component';
import { atendimentoViewResolver } from './components/atendimento-view/atendimento-view.resolver';
import { AtendimentoViewComponent } from './components/atendimento-view/atendimento-view.component';

export const ATENDIMENTO_ROUTES: Routes = [
  {
    path: '',
    component: AtendimentosComponent,
    data: { title: 'Atendimento' },
  },
  {
    path: 'criar',
    component: AtendimentoFormComponent,
    data: {
      action: FormActionEnum.Create,
      title: 'Incluir Atendimento',
    },
    resolve: { preload: atendimentoFormResolver },
  },
  {
    path: 'editar/:id',
    component: AtendimentoFormComponent,
    data: {
      action: FormActionEnum.Edit,
      title: 'Editar Atendimento',
    },
    resolve: { preload: atendimentoFormResolver },
  },
  {
    path: 'visualizar/:id',
    component: AtendimentoViewComponent,
    data: {
      action: FormActionEnum.View,
      title: 'Visualizar Atendimento',
    },
    resolve: { preload: atendimentoViewResolver },
  },
];
