import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { HttpParams } from '@angular/common/http';
import { TableLazyLoadEvent } from 'primeng/table';
import { AutocompleteBuscaDto } from '../../../../core/models/autocomplete-busca-dto';
import { PagedResult } from '../../../../core/models/paged-result.model';
import { NotaDto, PessoaDto, PessoaListDto } from '../models/pessoa-dtos';

import {
  AddPessoaViewModel,
  UpdatePessoaViewModel,
} from '../models/pessoa-viewmodels';
import { HttpService } from './../../../../core/services/http.service';

@Injectable({
  providedIn: 'root',
})
export class PessoaService {
  private recurso: string = 'pessoa';

  constructor(private http: HttpService) {}

  list(event: TableLazyLoadEvent): Observable<PagedResult<PessoaListDto>> {
    return this.http
      .post(`${this.recurso}/list`, event)
      .pipe(map((response) => response.data));
  }

  get(id: string): Observable<PessoaDto> {
    return this.http
      .get(`${this.recurso}/${id}`)
      .pipe(map((response) => response.data));
  }

  getNotas(pessoaId: string): Observable<NotaDto[]> {
    return this.http
      .get(`${this.recurso}/notas/${pessoaId}`)
      .pipe(map((response) => response.data));
  }

  create(viewModel: AddPessoaViewModel): Observable<string | null> {
    return this.http
      .post(this.recurso, viewModel)
      .pipe(map((response) => response.data));
  }

  update(viewModel: UpdatePessoaViewModel): Observable<any> {
    return this.http
      .put(this.recurso, viewModel)
      .pipe(map((response) => response.data));
  }

  buscarPessoa(
    razaoSocial: string,
    perfis: number[] | null
  ): Observable<AutocompleteBuscaDto[]> {
    let params = new HttpParams().set('razaoSocial', razaoSocial);

    if (perfis != null)
      perfis.forEach((num, index) => {
        params = params.append(`perfis[${index}]`, num.toString());
      });

    return this.http
      .get(`${this.recurso}/buscar-pessoa`, params)
      .pipe(map((response) => response.data));
  }

  delete(id: string): Observable<any> {
    return this.http
      .delete(`${this.recurso}/${id}`)
      .pipe(map((response) => response.data));
  }
}
