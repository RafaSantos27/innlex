import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { ProximoCompromissoDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir lista de próximos compromissos
 */
@Component({
  selector: 'app-proximos-compromissos',
  standalone: true,
  imports: [CommonModule, CardModule, TableModule, TagModule],
  template: `
    <p-card header="Próximos Compromissos" [style]="{ height: '100%' }">
      <p-table 
        [value]="compromissos" 
        [paginator]="false"
        [scrollable]="true"
        scrollHeight="350px"
        styleClass="p-datatable-sm">
        <ng-template pTemplate="header">
          <tr>
            <th style="width: 100px">Tipo</th>
            <th>Título</th>
            <th style="width: 150px">Data/Hora</th>
            <th>Caso</th>
          </tr>
        </ng-template>
        <ng-template pTemplate="body" let-compromisso>
          <tr>
            <td>
              <p-tag 
                [value]="compromisso.tipo" 
                [severity]="getTipoSeverity(compromisso.tipo)">
              </p-tag>
            </td>
            <td>
              <div class="flex flex-column gap-1">
                <span class="font-semibold">{{ compromisso.titulo }}</span>
                <small *ngIf="compromisso.local" class="text-500">
                  <i class="pi pi-map-marker"></i> {{ compromisso.local }}
                </small>
              </div>
            </td>
            <td>
              <div class="flex flex-column gap-1">
                <span>{{ compromisso.dataHora | date: 'dd/MM/yyyy' }}</span>
                <small class="text-500">{{ compromisso.dataHora | date: 'HH:mm' }}</small>
              </div>
            </td>
            <td>
              <span *ngIf="compromisso.caso" class="text-sm">{{ compromisso.caso }}</span>
              <span *ngIf="!compromisso.caso" class="text-500 text-sm">-</span>
            </td>
          </tr>
        </ng-template>
        <ng-template pTemplate="emptymessage">
          <tr>
            <td colspan="4" class="text-center p-4">
              <div class="flex flex-column align-items-center gap-2">
                <i class="pi pi-calendar text-4xl text-400"></i>
                <p class="text-500 m-0">Nenhum compromisso próximo</p>
              </div>
            </td>
          </tr>
        </ng-template>
      </p-table>
    </p-card>
  `,
})
export class ProximosCompromissosComponent {
  @Input() compromissos: ProximoCompromissoDTO[] = [];

  getTipoSeverity(tipo: string): string {
    const severities: { [key: string]: string } = {
      'Audiência': 'danger',
      'Prazo': 'warning',
      'Evento': 'info',
      'Tarefa': 'success',
    };
    return severities[tipo] || 'info';
  }
}
