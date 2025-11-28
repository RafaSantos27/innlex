import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChartModule } from 'primeng/chart';
import { CardModule } from 'primeng/card';
import { EvolucaoCasosDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir gráfico de evolução de casos
 */
@Component({
  selector: 'app-evolucao-casos-chart',
  standalone: true,
  imports: [CommonModule, ChartModule, CardModule],
  template: `
    <p-card header="Evolução de Casos" [style]="{ height: '100%' }">
      <p-chart 
        type="line" 
        [data]="chartData" 
        [options]="chartOptions"
        [style]="{ height: '350px' }">
      </p-chart>
    </p-card>
  `,
})
export class EvolucaoCasosChartComponent implements OnChanges {
  @Input() dados: EvolucaoCasosDTO[] = [];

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
          label: 'Casos Novos',
          data: this.dados.map(d => d.casosNovos),
          fill: false,
          borderColor: documentStyle.getPropertyValue('--blue-500'),
          backgroundColor: documentStyle.getPropertyValue('--blue-500'),
          tension: 0.4,
        },
        {
          label: 'Casos Concluídos',
          data: this.dados.map(d => d.casosConcluidos),
          fill: false,
          borderColor: documentStyle.getPropertyValue('--green-500'),
          backgroundColor: documentStyle.getPropertyValue('--green-500'),
          tension: 0.4,
        },
        {
          label: 'Casos Ativos',
          data: this.dados.map(d => d.casosAtivos),
          fill: false,
          borderColor: documentStyle.getPropertyValue('--orange-500'),
          backgroundColor: documentStyle.getPropertyValue('--orange-500'),
          tension: 0.4,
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

