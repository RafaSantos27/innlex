import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { ModalService } from '../../../../../shared/services/modal.service';
import { EventoDto } from '../../models/agenda-dto';
import { AgendaService } from '../../services/agenda.service';

@Component({
  selector: 'app-evento-view',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonModule],
  templateUrl: 'evento-view.component.html',
})
export class EventoViewComponent extends BaseFormComponent {
  evento: EventoDto | null = null;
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
    this.agendaService.getEvento(id).subscribe((data) => (this.evento = data));

  editar = () =>
    this.modalService
      .eventoForm(this.evento!.id, null, null, true)
      .subscribe((data) => {
        if (data) this.load(this.evento!.id);
      });

  fechar = () => this.ref.close();
}
