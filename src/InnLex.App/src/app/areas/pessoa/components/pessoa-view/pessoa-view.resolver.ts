import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { catchError, forkJoin, map, of } from 'rxjs';
import { NotaDto, PessoaDto } from '../../models/pessoa-dtos';
import { PessoaService } from '../../services/pessoa.service';

interface IReturn {
  pessoa: PessoaDto | undefined;
  notas: NotaDto[] | undefined;
}

export const pessoaViewResolver: ResolveFn<IReturn> = (route, state) => {
  const router = inject(Router);
  const pessoaService = inject(PessoaService);

  return forkJoin([
    pessoaService.get(route.params['id']),
    pessoaService.getNotas(route.params['id']),
  ]).pipe(
    map((reponses) => {
      return {
        pessoa: reponses[0],
        notas: reponses[1],
      };
    }),
    catchError(() => {
      router.navigate(['/error']);

      return of();
    })
  );
};
