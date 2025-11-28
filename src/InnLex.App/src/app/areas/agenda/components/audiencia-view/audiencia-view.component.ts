import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { ModalService } from '../../../../../shared/services/modal.service';
import { AudienciaDto } from '../../models/agenda-dto';
import { AgendaService } from '../../services/agenda.service';

@Component({
  selector: 'app-audiencia-view',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonModule],
  templateUrl: 'audiencia-view.component.html',
})
export class AudienciaViewComponent extends BaseFormComponent {
  audiencia: AudienciaDto | null = null;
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
    this.agendaService
      .getAudiencia(id)
      .subscribe((data) => (this.audiencia = data));

  editar = () =>
    this.modalService
      .audienciaForm(this.audiencia!.id, null)
      .subscribe((data) => {
        if (data) this.load(this.audiencia!.id);
      });
      
  fechar = () => this.ref.close();
}
