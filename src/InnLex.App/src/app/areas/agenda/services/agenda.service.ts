import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { HttpParams } from '@angular/common/http';
import { AutocompleteBuscaDto } from '../../../../core/models/autocomplete-busca-dto';
import { AgendaDto, AudienciaDto, EventoDto, PrazoDto, TarefaDto } from '../models/agenda-dto';
import {
  AddAudienciaViewModel,
  AddEventoViewModel,
  AddPrazoViewModel,
  AddTarefaViewModel,
  AlterarDatasViewModel,
  UpdateAudienciaViewModel,
  UpdateEventoViewModel,
  UpdatePrazoViewModel,
  UpdateTarefaViewModel,
} from '../models/agenda-viemodels';
import { HttpService } from './../../../../core/services/http.service';

@Injectable({
  providedIn: 'root',
})
export class AgendaService {
  private recurso: string = 'agenda';

  constructor(private http: HttpService) {}

  list(from: string, to: string): Observable<AgendaDto[]> {
    return this.http
      .get(`${this.recurso}/${from}/${to}`)
      .pipe(map((response) => response.data));
  }

  createTarefa(viewModel: AddTarefaViewModel): Observable<string | null> {
    return this.http
      .post(`${this.recurso}/tarefa`, viewModel)
      .pipe(map((response) => response.data));
  }

  updateTarefa(viewModel: UpdateTarefaViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/tarefa`, viewModel)
      .pipe(map((response) => response.data));
  }

  updateTarefaAlterarDatas(viewModel: AlterarDatasViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/tarefa/alterar-datas`, viewModel)
      .pipe(map((response) => response.data));
  }

  getTarefa(id: string): Observable<TarefaDto> {
    return this.http
      .get(`${this.recurso}/tarefa/${id}`)
      .pipe(map((response) => response.data));
  }

  deleteTarefa(id: string): Observable<any> {
    return this.http
      .delete(`${this.recurso}/tarefa/${id}`)
      .pipe(map((response) => response.data));
  }

  createPrazo(viewModel: AddPrazoViewModel): Observable<string | null> {
    return this.http
      .post(`${this.recurso}/prazo`, viewModel)
      .pipe(map((response) => response.data));
  }

  updatePrazo(viewModel: UpdatePrazoViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/prazo`, viewModel)
      .pipe(map((response) => response.data));
  }

  updatePrazoAlterarDatas(viewModel: AlterarDatasViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/prazo/alterar-datas`, viewModel)
      .pipe(map((response) => response.data));
  }

  getPrazo(id: string): Observable<PrazoDto> {
    return this.http
      .get(`${this.recurso}/prazo/${id}`)
      .pipe(map((response) => response.data));
  }

  deletePrazo(id: string): Observable<any> {
    return this.http
      .delete(`${this.recurso}/prazo/${id}`)
      .pipe(map((response) => response.data));
  }

  createEvento(viewModel: AddEventoViewModel): Observable<string | null> {
    return this.http
      .post(`${this.recurso}/evento`, viewModel)
      .pipe(map((response) => response.data));
  }

  updateEvento(viewModel: UpdateEventoViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/evento`, viewModel)
      .pipe(map((response) => response.data));
  }

  updateEventoAlterarDatas(viewModel: AlterarDatasViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/evento/alterar-datas`, viewModel)
      .pipe(map((response) => response.data));
  }

  getEvento(id: string): Observable<EventoDto> {
    return this.http
      .get(`${this.recurso}/evento/${id}`)
      .pipe(map((response) => response.data));
  }

  deleteEvento(id: string): Observable<any> {
    return this.http
      .delete(`${this.recurso}/evento/${id}`)
      .pipe(map((response) => response.data));
  }

  createAudiencia(viewModel: AddAudienciaViewModel): Observable<string | null> {
    return this.http
      .post(`${this.recurso}/audiencia`, viewModel)
      .pipe(map((response) => response.data));
  }

  updateAudiencia(viewModel: UpdateAudienciaViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/audiencia`, viewModel)
      .pipe(map((response) => response.data));
  }

  updateAudienciaAlterarDatas(viewModel: AlterarDatasViewModel): Observable<string | null> {
    return this.http
      .put(`${this.recurso}/audiencia/alterar-datas`, viewModel)
      .pipe(map((response) => response.data));
  }

  getAudiencia(id: string): Observable<AudienciaDto> {
    return this.http
      .get(`${this.recurso}/audiencia/${id}`)
      .pipe(map((response) => response.data));
  }

  deleteAudiencia(id: string): Observable<any> {
    return this.http
      .delete(`${this.recurso}/audiencia/${id}`)
      .pipe(map((response) => response.data));
  }

  buscarCasoAtendimento(titulo: string): Observable<AutocompleteBuscaDto[]> {
    const params = new HttpParams().set('termo', titulo);

    return this.http
      .get(`${this.recurso}/buscar-caso-atendimento`, params)
      .pipe(map((response) => response.data));
  }
}
