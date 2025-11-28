import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { ConfiguracaoDto } from '../models/configuracao-dtos';
import { UpdateConfiguracaoViewModel } from '../models/configuracao-viewmodels';
import { HttpService } from './../../../../core/services/http.service';

@Injectable({
  providedIn: 'root',
})
export class ConfiguracaoService {
  private recurso: string = 'configuracao';

  constructor(private http: HttpService) {}

  get(): Observable<ConfiguracaoDto> {
    return this.http.get(this.recurso).pipe(map((response) => response.data));
  }

  update(data: UpdateConfiguracaoViewModel): Observable<any> {
    return this.http
      .post(this.recurso, data)
      .pipe(map((response) => response.data));
  }
}
