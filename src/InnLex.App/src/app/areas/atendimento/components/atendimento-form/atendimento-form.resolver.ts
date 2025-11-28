import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { SelectItem } from 'primeng/api';
import { catchError, forkJoin, map, of } from 'rxjs';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { EnumService } from '../../../../../core/services/enum.service';
import { AnotacaoDto, AtendimentoDto } from '../../models/atendimento-dtos';
import { AtendimentoService } from '../../services/atendimento.service';

interface IReturn {
  atendimento: AtendimentoDto | undefined;
  primeiraAnotacao: AnotacaoDto | undefined;
  prioridades: SelectItem[];
}

export const atendimentoFormResolver: ResolveFn<IReturn> = (route, state) => {
  const router = inject(Router);
  const atendimentoService = inject(AtendimentoService);
  const enumService = inject(EnumService);

  return forkJoin([
    route.data['action'] == FormActionEnum.Edit
      ? atendimentoService.get(route.params['id'])
      : of(undefined),
    route.data['action'] == FormActionEnum.Edit
      ? atendimentoService.getParimeiraAnotacao(route.params['id'])
      : of(undefined),
    enumService.prioridades(),
  ]).pipe(
    map((reponses) => {
      return {
        atendimento: reponses[0],
        primeiraAnotacao: reponses[1],
        prioridades: reponses[2],
      };
    }),
    catchError(() => {
      router.navigate(['/error']);

      return of();
    })
  );
};
