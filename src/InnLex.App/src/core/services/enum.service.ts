import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { SelectItem } from 'primeng/api';
import { HttpService } from './http.service';

@Injectable({
  providedIn: 'root',
})
export class EnumService {
  private recurso: string = 'enum';

  constructor(private http: HttpService) {}

  tipoPerfil(
    addEmpty: boolean = false,
    usuario: boolean = false
  ): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-perfil/${addEmpty}/${usuario}`)
      .pipe(map((response) => response.data));
  }

  tipoTelefone(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-telefone/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoEmail(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-email/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoEndereco(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-endereco/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  uf(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/uf/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tratamento(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tratamento/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoContaBancaria(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-conta-bancaria/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoInstancia(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-instancia/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  prioridades(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/prioridade/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoPrioridadeTarefa(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tarefa/tipo-prioridade/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoAlerta(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-alerta/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoRecorrencia(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-recorrencia/${addEmpty}`)
      .pipe(map((response) => response.data));
  }

  tipoModalidade(addEmpty: boolean = false): Observable<SelectItem[]> {
    return this.http
      .get(`${this.recurso}/tipo-modalidade/${addEmpty}`)
      .pipe(map((response) => response.data));
  }
}
