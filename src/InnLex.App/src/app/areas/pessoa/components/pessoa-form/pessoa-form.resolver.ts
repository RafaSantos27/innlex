import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { SelectItem } from 'primeng/api';
import { catchError, forkJoin, map, of } from 'rxjs';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { EnumService } from '../../../../../core/services/enum.service';
import { NotaDto, PessoaDto } from '../../models/pessoa-dtos';
import { PessoaService } from '../../services/pessoa.service';

interface IReturn {
  pessoa: PessoaDto | undefined;
  notas: NotaDto[];
  tipoPerfil: SelectItem[];
  tipoTelefone: SelectItem[];
  tipoEmail: SelectItem[];
  tipoEndereco: SelectItem[];
  uf: SelectItem[];
  tratamento: SelectItem[];
  tipoContaBancaria: SelectItem[];
}

export const pessoaFormResolver: ResolveFn<IReturn> = (route, state) => {
  const router = inject(Router);
  const pessoaService = inject(PessoaService);
  const enumService = inject(EnumService);

  return forkJoin([
    route.data['action'] == FormActionEnum.Edit
      ? pessoaService.get(route.params['id'])
      : of(undefined),
    route.data['action'] == FormActionEnum.Edit
      ? pessoaService.getNotas(route.params['id'])
      : of([]),
    enumService.tipoPerfil(),
    enumService.tipoTelefone(),
    enumService.tipoEmail(),
    enumService.tipoEndereco(),
    enumService.uf(),
    enumService.tratamento(),
    enumService.tipoContaBancaria(),
  ]).pipe(
    map((reponses) => {
      return {
        pessoa: reponses[0],
        notas: reponses[1],
        tipoPerfil: reponses[2],
        tipoTelefone: reponses[3],
        tipoEmail: reponses[4],
        tipoEndereco: reponses[5],
        uf: reponses[6],
        tratamento: reponses[7],
        tipoContaBancaria: reponses[8],
      };
    }),
    catchError(() => {
      router.navigate(['/error']);

      return of();
    })
  );
};
