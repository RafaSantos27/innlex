import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { ModalService } from '../../../../../shared/services/modal.service';
import { TarefaDto } from '../../models/agenda-dto';
import { AgendaService } from '../../services/agenda.service';

@Component({
  selector: 'app-tarefa-view',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonModule],
  templateUrl: 'tarefa-view.component.html',
})
export class TarefaViewComponent extends BaseFormComponent {
  tarefa: TarefaDto | null = null;
  modalService = inject(ModalService);

  constructor(
    private ref: DynamicDialogRef,
    public config: DynamicDialogConfig,
    private agendaService: AgendaService
  ) {
    super();

    this.load(this.config.data);
  }

  load = (id: string) =>
    this.agendaService.getTarefa(id).subscribe((data) => (this.tarefa = data));

  editar = () =>
    this.modalService.tarefaForm(this.tarefa!.id, null).subscribe((data) => {
      if (data) this.load(this.tarefa!.id);
    });

  fechar = () => this.ref.close();
}
