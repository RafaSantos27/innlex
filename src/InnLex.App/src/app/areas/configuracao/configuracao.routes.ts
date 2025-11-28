import { Routes } from '@angular/router';
import { ConfiguracaoFormComponent } from './components/configuracao-form/configuracao-form.component';
import { configuracaoFormResolver } from './components/configuracao-form/configuracao-from.resolver';

export const CONFIGURACAO_ROUTES: Routes = [
  {
    path: '',
    component: ConfiguracaoFormComponent,
    data: { title: 'Configurações' },
    resolve: { preload: configuracaoFormResolver },
  },
];
