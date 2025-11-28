import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { catchError, forkJoin, map, of } from 'rxjs';
import { ConfiguracaoDto } from '../../models/configuracao-dtos';
import { ConfiguracaoService } from '../../services/configuracao.service';

interface IReturn {
  configuracao: ConfiguracaoDto;
}

export const configuracaoFormResolver: ResolveFn<IReturn> = (route, state) => {
  const router = inject(Router);
  const configuracaoService = inject(ConfiguracaoService);

  return forkJoin([configuracaoService.get()]).pipe(
    map((reponses) => {
      return {
        configuracao: reponses[0],
      };
    }),
    catchError(() => {
      router.navigate(['/error']);

      return of();
    })
  );
};
