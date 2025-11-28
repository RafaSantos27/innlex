import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MetricaCardComponent } from './metrica-card.component';
import { MetricasPrincipaisDTO } from '../../models/dashboard-dtos';

/**
 * Componente para exibir grid de métricas
 */
@Component({
  selector: 'app-metricas-grid',
  standalone: true,
  imports: [CommonModule, MetricaCardComponent],
  template: `
    <div class="grid" *ngIf="metricas">
      <!-- Casos Ativos -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Casos Ativos"
          [valor]="metricas.totalCasosAtivos"
          subtitulo="Em andamento"
          icone="pi-briefcase"
          color="blue">
        </app-metrica-card>
      </div>

      <!-- Casos Concluídos -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Casos Concluídos"
          [valor]="metricas.totalCasosConcluidos"
          subtitulo="Finalizados"
          icone="pi-check-circle"
          color="green">
        </app-metrica-card>
      </div>

      <!-- Atendimentos do Mês -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Atendimentos do Mês"
          [valor]="metricas.totalAtendimentosMes"
          subtitulo="Realizados e agendados"
          icone="pi-calendar"
          color="purple">
        </app-metrica-card>
      </div>

      <!-- Atendimentos Pendentes -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Atendimentos Pendentes"
          [valor]="metricas.totalAtendimentosPendentes"
          subtitulo="Aguardando conclusão"
          icone="pi-clock"
          color="orange">
        </app-metrica-card>
      </div>

      <!-- Compromissos Hoje -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Compromissos Hoje"
          [valor]="metricas.totalCompromissosHoje"
          subtitulo="Agenda do dia"
          icone="pi-calendar-plus"
          color="cyan">
        </app-metrica-card>
      </div>

      <!-- Compromissos Esta Semana -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Esta Semana"
          [valor]="metricas.totalCompromissosSemana"
          subtitulo="Próximos 7 dias"
          icone="pi-calendar-times"
          color="indigo">
        </app-metrica-card>
      </div>

      <!-- Clientes Ativos -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Clientes Ativos"
          [valor]="metricas.totalClientesAtivos"
          subtitulo="Cadastrados"
          icone="pi-users"
          color="teal">
        </app-metrica-card>
      </div>

      <!-- Prazos Vencendo -->
      <div class="col-12 md:col-6 lg:col-3">
        <app-metrica-card
          titulo="Prazos Esta Semana"
          [valor]="metricas.totalPrazosVencendoSemana"
          subtitulo="Requerem atenção"
          icone="pi-exclamation-triangle"
          color="red">
        </app-metrica-card>
      </div>
    </div>
  `,
})
export class MetricasGridComponent {
  @Input() metricas?: MetricasPrincipaisDTO;
}
