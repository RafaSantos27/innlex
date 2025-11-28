import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { MessageModule } from 'primeng/message';
import { DashboardService } from './services/dashboard.service';
import { DashboardGeralDTO } from './models/dashboard-dtos';
import { MetricasGridComponent } from './components/metricas-cards/metricas-grid.component';
import { EvolucaoCasosChartComponent } from './components/graficos/evolucao-casos-chart.component';
import { EvolucaoAtendimentosChartComponent } from './components/graficos/evolucao-atendimentos-chart.component';
import { CasosStatusChartComponent } from './components/graficos/casos-status-chart.component';
import { AtendimentosPrioridadeChartComponent } from './components/graficos/atendimentos-prioridade-chart.component';
import { ProximosCompromissosComponent } from './components/listas/proximos-compromissos.component';
import { KpiPerformanceComponent } from './components/performance/kpi-performance.component';

/**
 * Componente principal do Dashboard
 */
@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    ProgressSpinnerModule,
    MessageModule,
    MetricasGridComponent,
    EvolucaoCasosChartComponent,
    EvolucaoAtendimentosChartComponent,
    CasosStatusChartComponent,
    AtendimentosPrioridadeChartComponent,
    ProximosCompromissosComponent,
    KpiPerformanceComponent,
  ],
  template: `
    <div class="dashboard-container">
      <!-- Header -->
      <div class="mb-4">
        <h1 class="text-4xl font-bold text-900 mb-2">Dashboard</h1>
        <p class="text-600 text-lg">Visão geral do sistema</p>
      </div>

      <!-- Loading -->
      <div *ngIf="loading" class="flex justify-content-center align-items-center p-8">
        <p-progressSpinner />
      </div>

      <!-- Error -->
      <div *ngIf="erro && !loading" class="mb-4">
        <p-message 
          severity="error" 
          [text]="erro"
          styleClass="w-full">
        </p-message>
      </div>

      <!-- Dashboard Content -->
      <div *ngIf="!loading && !erro && dashboard">
        <!-- Métricas Principais -->
        <div class="mb-4">
          <app-metricas-grid [metricas]="dashboard.metricas" />
        </div>

        <!-- KPIs de Performance -->
        <div class="mb-4">
          <app-kpi-performance [metricas]="dashboard.metricas" />
        </div>

        <!-- Gráficos - Primeira Linha -->
        <div class="grid mb-4">
          <div class="col-12 lg:col-6">
            <app-evolucao-casos-chart [dados]="dashboard.evolucaoCasos" />
          </div>
          <div class="col-12 lg:col-6">
            <app-evolucao-atendimentos-chart [dados]="dashboard.evolucaoAtendimentos" />
          </div>
        </div>

        <!-- Gráficos - Segunda Linha -->
        <div class="grid mb-4">
          <div class="col-12 lg:col-4">
            <app-casos-status-chart [dados]="dashboard.casosPorStatus" />
          </div>
          <div class="col-12 lg:col-4">
            <app-atendimentos-prioridade-chart [dados]="dashboard.atendimentosPorPrioridade" />
          </div>
          <div class="col-12 lg:col-4">
            <app-proximos-compromissos [compromissos]="dashboard.proximosCompromissos" />
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [
    `
      .dashboard-container {
        padding: 1.5rem;
      }

      @media (max-width: 768px) {
        .dashboard-container {
          padding: 1rem;
        }
      }
    `,
  ],
})
export class DashboardComponent implements OnInit {
  dashboard?: DashboardGeralDTO;
  loading = true;
  erro = '';

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.carregarDashboard();
  }

  /**
   * Carrega os dados do dashboard
   */
  private carregarDashboard(): void {
    this.loading = true;
    this.erro = '';

    this.dashboardService.obterDashboardGeral().subscribe({
      next: (dados) => {
        this.dashboard = dados;
        this.loading = false;
      },
      error: (error) => {
        console.error('Erro ao carregar dashboard:', error);
        this.erro = 'Erro ao carregar os dados do dashboard. Tente novamente mais tarde.';
        this.loading = false;
      },
    });
  }
}