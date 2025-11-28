import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CardModule } from 'primeng/card';
import { MetricasPrincipaisDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir KPIs de performance
 */
@Component({
  selector: 'app-kpi-performance',
  standalone: true,
  imports: [CommonModule, CardModule],
  template: `
    <p-card header="Indicadores de Performance" *ngIf="metricas">
      <div class="grid">
        <!-- Taxa de Conclusão de Casos -->
        <div class="col-12 md:col-6 lg:col-3">
          <div class="flex flex-column gap-2 p-3 border-round-lg surface-100">
            <span class="text-500 text-sm font-medium">Taxa de Conclusão</span>
            <div class="flex align-items-baseline gap-2">
              <span class="text-900 font-bold text-2xl">{{ taxaConclusaoCasos }}%</span>
              <span class="text-500 text-xs">casos</span>
            </div>
            <div class="w-full bg-gray-300 border-round" style="height: 4px;">
              <div 
                class="bg-green-500 border-round h-full" 
                [style.width.%]="taxaConclusaoCasos">
              </div>
            </div>
          </div>
        </div>

        <!-- Taxa de Atendimentos Pendentes -->
        <div class="col-12 md:col-6 lg:col-3">
          <div class="flex flex-column gap-2 p-3 border-round-lg surface-100">
            <span class="text-500 text-sm font-medium">Atend. Pendentes</span>
            <div class="flex align-items-baseline gap-2">
              <span class="text-900 font-bold text-2xl">{{ taxaAtendimentosPendentes }}%</span>
              <span class="text-500 text-xs">do total</span>
            </div>
            <div class="w-full bg-gray-300 border-round" style="height: 4px;">
              <div 
                class="bg-orange-500 border-round h-full" 
                [style.width.%]="taxaAtendimentosPendentes">
              </div>
            </div>
          </div>
        </div>

        <!-- Média de Casos por Cliente -->
        <div class="col-12 md:col-6 lg:col-3">
          <div class="flex flex-column gap-2 p-3 border-round-lg surface-100">
            <span class="text-500 text-sm font-medium">Casos por Cliente</span>
            <div class="flex align-items-baseline gap-2">
              <span class="text-900 font-bold text-2xl">{{ mediaCasosPorCliente }}</span>
              <span class="text-500 text-xs">média</span>
            </div>
            <div class="w-full bg-gray-300 border-round" style="height: 4px;">
              <div 
                class="bg-blue-500 border-round h-full" 
                style="width: 60%">
              </div>
            </div>
          </div>
        </div>

        <!-- Produtividade do Mês -->
        <div class="col-12 md:col-6 lg:col-3">
          <div class="flex flex-column gap-2 p-3 border-round-lg surface-100">
            <span class="text-500 text-sm font-medium">Produtividade</span>
            <div class="flex align-items-baseline gap-2">
              <span class="text-900 font-bold text-2xl">{{ metricas.totalAtendimentosMes }}</span>
              <span class="text-500 text-xs">atend./mês</span>
            </div>
            <div class="w-full bg-gray-300 border-round" style="height: 4px;">
              <div 
                class="bg-purple-500 border-round h-full" 
                style="width: 75%">
              </div>
            </div>
          </div>
        </div>
      </div>
    </p-card>
  `,
})
export class KpiPerformanceComponent {
  @Input() metricas?: MetricasPrincipaisDTO;

  get taxaConclusaoCasos(): number {
    if (!this.metricas) return 0;
    const total = this.metricas.totalCasosAtivos + this.metricas.totalCasosConcluidos;
    if (total === 0) return 0;
    return Math.round((this.metricas.totalCasosConcluidos / total) * 100);
  }

  get taxaAtendimentosPendentes(): number {
    if (!this.metricas) return 0;
    const total = this.metricas.totalAtendimentosMes + this.metricas.totalAtendimentosPendentes;
    if (total === 0) return 0;
    return Math.round((this.metricas.totalAtendimentosPendentes / total) * 100);
  }

  get mediaCasosPorCliente(): number {
    if (!this.metricas || this.metricas.totalClientesAtivos === 0) return 0;
    const totalCasos = this.metricas.totalCasosAtivos + this.metricas.totalCasosConcluidos;
    return Math.round((totalCasos / this.metricas.totalClientesAtivos) * 10) / 10;
  }
}
