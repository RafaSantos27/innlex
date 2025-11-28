import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { catchError, forkJoin, map, of } from 'rxjs';
import { AnotacaoDto, AtendimentoDto } from '../../models/atendimento-dtos';
import { AtendimentoService } from '../../services/atendimento.service';

interface IReturn {
  atendimento: AtendimentoDto | undefined;
  anotacoes: AnotacaoDto[];
}

export const atendimentoViewResolver: ResolveFn<IReturn> = (route, state) => {
  const router = inject(Router);
  const atendimentoService = inject(AtendimentoService);

  return forkJoin([
    atendimentoService.get(route.params['id']),
    atendimentoService.getAnotacoes(route.params['id']),
  ]).pipe(
    map((reponses) => {
      return {
        atendimento: reponses[0],
        anotacoes: reponses[1],
      };
    }),
    catchError(() => {
      router.navigate(['/error']);

      return of();
    })
  );
};
