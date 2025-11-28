import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DialogService, DynamicDialogModule } from 'primeng/dynamicdialog';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { PagedResult } from '../../../../../core/models/paged-result.model';
import { ModalService } from '../../../../../shared/services/modal.service';
import { AtendimentoService } from '../../services/atendimento.service';
import { AtendimentosTabelaComponent } from './atendimentos-tabela..component';
import { AtendimentoListDto } from '../../models/atendimento-dtos';
import { StringHelper } from '../../../../../core/helpers/string.helpers';

@Component({
  selector: 'app-atendimentos',
  standalone: true,
  imports: [
    CommonModule,
    TableModule,
    ButtonModule,
    DynamicDialogModule,
    RouterModule,
    AtendimentosTabelaComponent,
  ],
  providers: [DialogService, ModalService],
  templateUrl: 'atendimentos.component.html',
})
export class AtendimentosComponent {
  sessionKey = StringHelper.getComponentName(AtendimentosComponent.name);

  data: PagedResult<AtendimentoListDto> = new PagedResult();

  constructor(
    private router: Router,
    private service: AtendimentoService,
    private modalService: ModalService
  ) {}

  loadData(event: TableLazyLoadEvent) {
    this.service.list(event).subscribe((data) => (this.data = data));
  }

  criar = () => this.router.navigate(['atendimentos/criar']);

  editar = (id: string) => this.router.navigate([`atendimentos/editar/${id}`]);

  previewPessoa(event: Event, id: string) {
    event.preventDefault();
    this.modalService.pessoaPreview(id);
  }
}
