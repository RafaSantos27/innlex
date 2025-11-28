import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { SelectItem } from 'primeng/api';
import { catchError, forkJoin, map, of } from 'rxjs';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { EnumService } from '../../../../../core/services/enum.service';
import { ContaService } from '../../../conta/services/conta.service';
import { CasoDto } from '../../models/caso-dtos';
import { CasoService } from '../../services/caso.service';

interface IReturn {
  caso: CasoDto | undefined;
  responsaveis: AutocompleteDto[];
  instancias: SelectItem[];
}

export const casoFormResolver: ResolveFn<IReturn> = (route, state) => {
  const router = inject(Router);
  const casoService = inject(CasoService);
  const contaService = inject(ContaService);
  const enumService = inject(EnumService);

  return forkJoin([
    route.data['action'] == FormActionEnum.Edit
      ? casoService.get(route.params['id'])
      : of(undefined),
    contaService.responsaveis(),
    enumService.tipoInstancia(),
  ]).pipe(
    map((reponses) => {
      return {
        caso: reponses[0],
        responsaveis: reponses[1],
        instancias: reponses[2],
      };
    }),
    catchError(() => {
      router.navigate(['/error']);

      return of();
    })
  );
};
