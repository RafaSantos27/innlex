import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChartModule } from 'primeng/chart';
import { CardModule } from 'primeng/card';
import { AtendimentosPorPrioridadeDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir gráfico de atendimentos por prioridade
 */
@Component({
  selector: 'app-atendimentos-prioridade-chart',
  standalone: true,
  imports: [CommonModule, ChartModule, CardModule],
  template: `
    <p-card header="Atendimentos por Prioridade" [style]="{ height: '100%' }">
      <p-chart 
        type="doughnut" 
        [data]="chartData" 
        [options]="chartOptions"
        [style]="{ height: '350px' }">
      </p-chart>
    </p-card>
  `,
})
export class AtendimentosPrioridadeChartComponent implements OnChanges {
  @Input() dados: AtendimentosPorPrioridadeDTO[] = [];

  chartData: any;
  chartOptions: any;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['dados'] && this.dados) {
      this.atualizarGrafico();
    }
  }

  private atualizarGrafico(): void {
    const documentStyle = getComputedStyle(document.documentElement);
    const textColor = documentStyle.getPropertyValue('--text-color');

    // Cores específicas para prioridades
    const coresPrioridade: { [key: string]: string } = {
      'Baixa': documentStyle.getPropertyValue('--green-500'),
      'Média': documentStyle.getPropertyValue('--blue-500'),
      'Alta': documentStyle.getPropertyValue('--orange-500'),
      'Urgente': documentStyle.getPropertyValue('--red-500'),
    };

    const cores = this.dados.map(d => 
      coresPrioridade[d.prioridade] || documentStyle.getPropertyValue('--gray-500')
    );

    this.chartData = {
      labels: this.dados.map(d => d.prioridade),
      datasets: [
        {
          data: this.dados.map(d => d.quantidade),
          backgroundColor: cores,
          hoverBackgroundColor: cores,
        },
      ],
    };

    this.chartOptions = {
      maintainAspectRatio: false,
      aspectRatio: 0.8,
      plugins: {
        legend: {
          labels: {
            color: textColor,
            usePointStyle: true,
          },
          position: 'bottom',
        },
      },
    };
  }
}
