import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CardModule } from 'primeng/card';

/**
 * Componente para exibir uma métrica individual em card
 */
@Component({
  selector: 'app-metrica-card',
  standalone: true,
  imports: [CommonModule, CardModule],
  template: `
    <div class="metric-card h-full">
      <div class="flex flex-column h-full p-3 border-round-lg" 
           [ngClass]="'surface-card border-1 border-' + color + '-500'">
        <div class="flex align-items-center justify-content-between mb-2">
          <span class="text-500 font-medium text-sm">{{ titulo }}</span>
          <i [class]="'pi ' + icone + ' text-' + color + '-500 text-xl'"></i>
        </div>
        <div class="text-900 font-bold text-3xl mb-2">{{ valor | number }}</div>
        <div *ngIf="subtitulo" class="text-500 text-sm">
          {{ subtitulo }}
        </div>
        <div *ngIf="variacao !== undefined" 
             class="flex align-items-center gap-2 mt-2"
             [ngClass]="variacao >= 0 ? 'text-green-500' : 'text-red-500'">
          <i [class]="'pi ' + (variacao >= 0 ? 'pi-arrow-up' : 'pi-arrow-down')"></i>
          <span class="font-semibold text-sm">{{ variacao > 0 ? '+' : '' }}{{ variacao }}%</span>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .metric-card {
      transition: all 0.3s ease;
    }
    
    .metric-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
    }
  `]
})
export class MetricaCardComponent {
  @Input() titulo: string = '';
  @Input() valor: number = 0;
  @Input() subtitulo?: string;
  @Input() icone: string = 'pi-chart-line';
  @Input() color: string = 'blue';
  @Input() variacao?: number;
}

