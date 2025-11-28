import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { HttpService } from '../../../../core/services/http.service';
import { DashboardGeralDTO, MetricasPrincipaisDTO } from '../models/dashboard-dtos';

/**
 * Serviço para operações do Dashboard
 */
@Injectable({
  providedIn: 'root',
})
export class DashboardService {
  private recurso: string = 'dashboard';

  constructor(private http: HttpService) {}

  /**
   * Obtém todos os dados do dashboard
   */
  obterDashboardGeral(): Observable<DashboardGeralDTO> {
    return this.http
      .get(this.recurso)
      .pipe(map((response: any) => response.data));
  }

  /**
   * Obtém apenas as métricas principais
   */
  obterMetricas(): Observable<MetricasPrincipaisDTO> {
    return this.http
      .get(`${this.recurso}/metricas`)
      .pipe(map((response: any) => response.data));
  }
}
