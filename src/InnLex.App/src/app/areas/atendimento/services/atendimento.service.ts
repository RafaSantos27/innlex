import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { HttpParams } from '@angular/common/http';
import { TableLazyLoadEvent } from 'primeng/table';
import { PagedResult } from '../../../../core/models/paged-result.model';
import {
  AnotacaoDto,
  AtendimentoDto,
  AtendimentoListDto,
} from '../models/atendimento-dtos';
import {
  AddAtendimentoViewModel,
  UpdateAtendimentoViewModel,
} from '../models/atendimento-viewmodels';
import { HttpService } from './../../../../core/services/http.service';

@Injectable({
  providedIn: 'root',
})
export class AtendimentoService {
  private recurso: string = 'atendimento';

  constructor(private http: HttpService) {}

  list(event: TableLazyLoadEvent): Observable<PagedResult<AtendimentoListDto>> {
    return this.http
      .post(`${this.recurso}/list`, event)
      .pipe(map((response) => response.data));
  }

  listPorPessoa(
    id: string,
    event: TableLazyLoadEvent
  ): Observable<PagedResult<AtendimentoListDto>> {
    return this.http
      .post(`${this.recurso}/list/${id}`, event)
      .pipe(map((response) => response.data));
  }

  get(id: string): Observable<AtendimentoDto> {
    return this.http
      .get(`${this.recurso}/${id}`)
      .pipe(map((response) => response.data));
  }

  getAnotacoes(id: string): Observable<AnotacaoDto[]> {
    return this.http
      .get(`${this.recurso}/anotacoes/${id}`)
      .pipe(map((response) => response.data));
  }

  getParimeiraAnotacao(id: string): Observable<AnotacaoDto> {
    return this.http
      .get(`${this.recurso}/primeira-anotacao/${id}`)
      .pipe(map((response) => response.data));
  }

  create(viewModel: AddAtendimentoViewModel): Observable<string | null> {
    return this.http
      .post(this.recurso, viewModel)
      .pipe(map((response) => response.data));
  }

  update(viewModel: UpdateAtendimentoViewModel): Observable<any> {
    return this.http
      .put(this.recurso, viewModel)
      .pipe(map((response) => response.data));
  }

  adicionarAnotacao(
    id: string,
    anotacao: string,
    privado: boolean
  ): Observable<AnotacaoDto> {
    const params = new HttpParams()
      .set('id', id)
      .set('anotacao', anotacao)
      .set('privado', privado);

    return this.http
      .post(`${this.recurso}/adicionar-anotacao`, undefined, params)
      .pipe(map((response) => response.data));
  }

  atualizarAnotacao(
    id: string,
    anotacao: string,
    privado: boolean
  ): Observable<AnotacaoDto> {
    const params = new HttpParams()
      .set('id', id)
      .set('anotacao', anotacao)
      .set('privado', privado);

    return this.http
      .post(`${this.recurso}/atualizar-anotacao`, undefined, params)
      .pipe(map((response) => response.data));
  }

  encerrar(id: string): Observable<AtendimentoDto> {
    const params = new HttpParams().set('id', id);

    return this.http
      .post(`${this.recurso}/encerrar`, undefined, params)
      .pipe(map((response) => response.data));
  }

  reabrir(id: string): Observable<AtendimentoDto> {
    const params = new HttpParams().set('id', id);

    return this.http
      .post(`${this.recurso}/reabrir`, undefined, params)
      .pipe(map((response) => response.data));
  }
}
