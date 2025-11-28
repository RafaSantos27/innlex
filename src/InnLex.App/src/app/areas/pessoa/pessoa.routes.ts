import { Routes } from '@angular/router';
import { PessoasComponent } from './components/pessoas/pessoas.component';
import { PessoaFormComponent } from './components/pessoa-form/pessoa-form.component';
import { pessoaFormResolver } from './components/pessoa-form/pessoa-form.resolver';
import { FormActionEnum } from '../../../core/enums/form-action.enum';
import { PessoaViewComponent } from './components/pessoa-view/pessoa-view.component';
import { pessoaViewResolver } from './components/pessoa-view/pessoa-view.resolver';

export const PESSOA_ROUTES: Routes = [
  {
    path: '',
    component: PessoasComponent,
    data: { title: 'Contatos' },
  },
  {
    path: 'criar',
    component: PessoaFormComponent,
    data: {
      action: FormActionEnum.Create,
      title: 'Incluir Contato',
    },
    resolve: { preload: pessoaFormResolver },
  },
  {
    path: 'editar/:id',
    component: PessoaFormComponent,
    data: {
      action: FormActionEnum.Edit,
      title: 'Editar Contato',
    },
    //resolve: { preload: pessoaFormResolver },
  },
  {
    path: 'visualizar/:id',
    component: PessoaViewComponent,
    data: {
      action: FormActionEnum.View,
      title: 'Visualizar Contato',
    },
    resolve: { preload: pessoaViewResolver },
  },
];
