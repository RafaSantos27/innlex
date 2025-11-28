import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { ModalService } from '../../../../../shared/services/modal.service';
import { PrazoDto } from '../../models/agenda-dto';
import { AgendaService } from '../../services/agenda.service';

@Component({
  selector: 'app-prazo-view',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ButtonModule],
  templateUrl: 'prazo-view.component.html',
})
export class PrazoViewComponent extends BaseFormComponent {
  prazo: PrazoDto | null = null;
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
    this.agendaService.getPrazo(id).subscribe((data) => (this.prazo = data));

  editar = () =>
    this.modalService.prazoForm(this.prazo!.id, null).subscribe((data) => {
      if (data) this.load(this.prazo!.id);
    });

  fechar = () => this.ref.close();
}
