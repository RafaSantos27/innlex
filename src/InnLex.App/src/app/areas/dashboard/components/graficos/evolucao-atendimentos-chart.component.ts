import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChartModule } from 'primeng/chart';
import { CardModule } from 'primeng/card';
import { EvolucaoAtendimentosDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir gráfico de evolução de atendimentos
 */
@Component({
  selector: 'app-evolucao-atendimentos-chart',
  standalone: true,
  imports: [CommonModule, ChartModule, CardModule],
  template: `
    <p-card header="Evolução de Atendimentos" [style]="{ height: '100%' }">
      <p-chart 
        type="bar" 
        [data]="chartData" 
        [options]="chartOptions"
        [style]="{ height: '350px' }">
      </p-chart>
    </p-card>
  `,
})
export class EvolucaoAtendimentosChartComponent implements OnChanges {
  @Input() dados: EvolucaoAtendimentosDTO[] = [];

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
    const textColorSecondary = documentStyle.getPropertyValue('--text-color-secondary');
    const surfaceBorder = documentStyle.getPropertyValue('--surface-border');

    this.chartData = {
      labels: this.dados.map(d => d.periodo),
      datasets: [
        {
          label: 'Realizados',
          backgroundColor: documentStyle.getPropertyValue('--green-500'),
          borderColor: documentStyle.getPropertyValue('--green-500'),
          data: this.dados.map(d => d.realizados),
        },
        {
          label: 'Agendados',
          backgroundColor: documentStyle.getPropertyValue('--blue-500'),
          borderColor: documentStyle.getPropertyValue('--blue-500'),
          data: this.dados.map(d => d.agendados),
        },
        {
          label: 'Cancelados',
          backgroundColor: documentStyle.getPropertyValue('--red-500'),
          borderColor: documentStyle.getPropertyValue('--red-500'),
          data: this.dados.map(d => d.cancelados),
        },
      ],
    };

    this.chartOptions = {
      maintainAspectRatio: false,
      aspectRatio: 0.6,
      plugins: {
        legend: {
          labels: {
            color: textColor,
          },
        },
      },
      scales: {
        x: {
          ticks: {
            color: textColorSecondary,
          },
          grid: {
            color: surfaceBorder,
          },
        },
        y: {
          ticks: {
            color: textColorSecondary,
          },
          grid: {
            color: surfaceBorder,
          },
        },
      },
    };
  }
}
