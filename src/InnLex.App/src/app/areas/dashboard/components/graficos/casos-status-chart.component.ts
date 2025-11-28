import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChartModule } from 'primeng/chart';
import { CardModule } from 'primeng/card';
import { CasosPorStatusDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir gráfico de casos por status
 */
@Component({
  selector: 'app-casos-status-chart',
  standalone: true,
  imports: [CommonModule, ChartModule, CardModule],
  template: `
    <p-card header="Casos por Status" [style]="{ height: '100%' }">
      <p-chart 
        type="doughnut" 
        [data]="chartData" 
        [options]="chartOptions"
        [style]="{ height: '350px' }">
      </p-chart>
    </p-card>
  `,
})
export class CasosStatusChartComponent implements OnChanges {
  @Input() dados: CasosPorStatusDTO[] = [];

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

    const cores = [
      documentStyle.getPropertyValue('--blue-500'),
      documentStyle.getPropertyValue('--green-500'),
      documentStyle.getPropertyValue('--orange-500'),
      documentStyle.getPropertyValue('--purple-500'),
      documentStyle.getPropertyValue('--cyan-500'),
      documentStyle.getPropertyValue('--red-500'),
    ];

    this.chartData = {
      labels: this.dados.map(d => d.status),
      datasets: [
        {
          data: this.dados.map(d => d.quantidade),
          backgroundColor: cores.slice(0, this.dados.length),
          hoverBackgroundColor: cores.slice(0, this.dados.length),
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
