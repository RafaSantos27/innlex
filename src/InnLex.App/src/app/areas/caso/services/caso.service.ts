import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { HttpParams } from '@angular/common/http';
import { TableLazyLoadEvent } from 'primeng/table';
import { AutocompleteBuscaDto } from '../../../../core/models/autocomplete-busca-dto';
import { PagedResult } from '../../../../core/models/paged-result.model';
import { HttpService } from './../../../../core/services/http.service';
import { CasoDto, CasoListDto } from '../models/caso-dtos';
import { AddCasoViewModel, UpdateCasoViewModel } from '../models/caso-viewmodels';

@Injectable({
  providedIn: 'root',
})
export class CasoService {
  private recurso: string = 'caso';

  constructor(private http: HttpService) {}

  list(event: TableLazyLoadEvent): Observable<PagedResult<CasoListDto>> {
    return this.http
      .post(`${this.recurso}/list`, event)
      .pipe(map((response) => response.data));
  }

  listPorPessoa(
    id: string,
    event: TableLazyLoadEvent
  ): Observable<PagedResult<CasoListDto>> {
    return this.http
      .post(`${this.recurso}/list/${id}`, event)
      .pipe(map((response) => response.data));
  }

  get(id: string): Observable<CasoDto> {
    return this.http
      .get(`${this.recurso}/${id}`)
      .pipe(map((response) => response.data));
  }

  create(viewModel: AddCasoViewModel): Observable<string | null> {
    return this.http
      .post(this.recurso, viewModel)
      .pipe(map((response) => response.data));
  }

  update(viewModel: UpdateCasoViewModel): Observable<any> {
    return this.http
      .put(this.recurso, viewModel)
      .pipe(map((response) => response.data));
  }

  buscarQualificacao(termo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', termo);

    return this.http
      .get(`${this.recurso}/buscar-qualificacao`, params)
      .pipe(map((response) => response.data));
  }

  buscarPasta(termo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', termo);

    return this.http
      .get(`${this.recurso}/buscar-pasta`, params)
      .pipe(map((response) => response.data));
  }

  buscarVara(termo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', termo);

    return this.http
      .get(`${this.recurso}/buscar-vara`, params)
      .pipe(map((response) => response.data));
  }

  buscarForo(termo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', termo);

    return this.http
      .get(`${this.recurso}/buscar-foro`, params)
      .pipe(map((response) => response.data));
  }

  buscarAcao(termo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', termo);

    return this.http
      .get(`${this.recurso}/buscar-acao`, params)
      .pipe(map((response) => response.data));
  }

  buscarCaso(titulo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', titulo);

    return this.http
      .get(`${this.recurso}/buscar-caso`, params)
      .pipe(map((response) => response.data));
  }
}
