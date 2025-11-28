import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, input, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { DialogService, DynamicDialogModule } from 'primeng/dynamicdialog';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { PagedResult } from '../../../../../core/models/paged-result.model';
import { ModalService } from '../../../../../shared/services/modal.service';
import { SharedDataService } from '../../../../../shared/services/shared-data.service';
import { AtendimentoListDto } from '../../models/atendimento-dtos';
import { AtendimentoService } from '../../services/atendimento.service';
import { StringHelper } from '../../../../../core/helpers/string.helpers';

@Component({
  selector: 'app-atendimentos-tabela',
  standalone: true,
  imports: [
    CommonModule,
    TableModule,
    ButtonModule,
    DynamicDialogModule,
    RouterModule,
    TagModule,
  ],
  providers: [DialogService, ModalService],
  templateUrl: 'atendimentos-tabela.component.html',
})
export class AtendimentosTabelaComponent implements OnInit {
  sessionKey: string | undefined = StringHelper.getComponentName(AtendimentosTabelaComponent.name)

  pessoaId = input<string | null | undefined>(null);

  data: PagedResult<AtendimentoListDto> = new PagedResult();

  clienteCriar: AutocompleteDto | null = null;

  constructor(
    private router: Router,
    private service: AtendimentoService,
    private modalService: ModalService,
    private sharedData: SharedDataService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    if (this.pessoaId() != null) this.sessionKey = undefined;
  }

  loadData(event: TableLazyLoadEvent) {
    if (this.pessoaId() == null)
      this.service.list(event).subscribe((data) => {
        this.data = data;
        this.cdr.detectChanges();
      });
    else
      this.service.listPorPessoa(this.pessoaId()!, event).subscribe((data) => {
        this.data = data;
        this.defineClienteCriar();
        this.cdr.detectChanges();
      });
  }

  defineClienteCriar() {
    if (this.pessoaId() == null) this.clienteCriar = null;

    const registro = this.data.list.find((x) => x.clienteId == this.pessoaId());

    if (registro)
      this.clienteCriar = { id: registro.clienteId, nome: registro.cliente, dados: null };
    else this.clienteCriar = null;
  }

  criar = () => this.router.navigate(['atendimentos/criar']);

  visualizar(event: Event, id: string) {
    event.preventDefault();
    this.router.navigate([`atendimentos/visualizar/${id}`]);
  }

  adicionar() {
    this.sharedData.setUsuarioAtendimento(this.clienteCriar!);

    this.router.navigate(['atendimentos/criar']);
  }

  editar = (id: string) => this.router.navigate([`atendimentos/editar/${id}`]);

  previewPessoa(event: Event, id: string) {
    event.preventDefault();
    this.modalService.pessoaPreview(id);
  }
}
