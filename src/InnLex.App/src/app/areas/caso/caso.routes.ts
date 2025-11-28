import { Routes } from '@angular/router';
import { CasosComponent } from './components/casos/casos.component';
import { CasoFormComponent } from './components/caso-form/caso-form.component';
import { FormActionEnum } from '../../../core/enums/form-action.enum';
import { casoFormResolver } from './components/caso-form/caso-form.resolver';
import { CasoFormEnum } from './components/caso-form/caso-form.enum';
import { CasoViewComponent } from './components/caso-view/caso-view.component';
import { casoViewResolver } from './components/caso-view/caso-view.resolver';

export const CASO_ROUTES: Routes = [
  {
    path: '',
    component: CasosComponent,
    data: { title: 'Casos e Processos' },
  },
  {
    path: 'criar/caso',
    component: CasoFormComponent,
    data: {
      action: FormActionEnum.Create,
      type: CasoFormEnum.Caso,
      title: 'Incluir Caso',
    },
    resolve: { preload: casoFormResolver },
  },
  {
    path: 'editar/caso/:id',
    component: CasoFormComponent,
    data: {
      action: FormActionEnum.Edit,
      type: CasoFormEnum.Caso,
      title: 'Editar Caso',
    },
    resolve: { preload: casoFormResolver },
  },
  {
    path: 'visualizar/caso/:id',
    component: CasoViewComponent,
    data: {
      type: CasoFormEnum.Caso,
      title: 'Visualizar Caso',
    },
    resolve: { preload: casoViewResolver },
  },
  {
    path: 'criar/processo',
    component: CasoFormComponent,
    data: {
      action: FormActionEnum.Create,
      type: CasoFormEnum.Processo,
      title: 'Incluir Processo',
    },
    resolve: { preload: casoFormResolver },
  },
  {
    path: 'editar/processo/:id',
    component: CasoFormComponent,
    data: {
      action: FormActionEnum.Edit,
      type: CasoFormEnum.Processo,
      title: 'Editar Processo',
    },
    resolve: { preload: casoFormResolver },
  },
  {
    path: 'visualizar/processo/:id',
    component: CasoViewComponent,
    data: {
      type: CasoFormEnum.Processo,
      title: 'Visualizar Processo',
    },
    resolve: { preload: casoViewResolver },
  },
];
