import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, input, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { MenuItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { DialogService, DynamicDialogModule } from 'primeng/dynamicdialog';
import { MenuModule } from 'primeng/menu';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { PagedResult } from '../../../../../core/models/paged-result.model';
import { ToastService } from '../../../../../core/services/toast.service';
import { ModalService } from '../../../../../shared/services/modal.service';
import { SharedDataService } from '../../../../../shared/services/shared-data.service';
import { CasoListDto } from '../../models/caso-dtos';
import { CasoService } from '../../services/caso.service';
import { StringHelper } from '../../../../../core/helpers/string.helpers';

@Component({
  selector: 'app-casos-tabela',
  standalone: true,
  imports: [
    CommonModule,
    TableModule,
    ButtonModule,
    RouterModule,
    DynamicDialogModule,
    MenuModule,
  ],
  providers: [DialogService, ModalService],
  templateUrl: 'casos-tabela.component.html',
})
export class CasosTabelaComponent implements OnInit {
  sessionKey: string | undefined = StringHelper.getComponentName(CasosTabelaComponent.name)

  pessoaId = input<string | null | undefined>(null);

  data: PagedResult<CasoListDto> = new PagedResult();

  acoesCriar: MenuItem[] = [
    {
      label: 'Caso',
      command: () => this.criarCaso(),
    },
    {
      label: 'Processo',
      command: () => this.criarProcesso(),
    },
  ];

  clienteCriar: AutocompleteDto | null = null;

  constructor(
    private router: Router,
    private service: CasoService,
    private modalService: ModalService,
    private toastService: ToastService,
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

  criarCaso() {
    this.sharedData.setUsuarioCaso(this.clienteCriar!);

    this.router.navigate(['casos-processos/criar/caso']);
  }

  criarProcesso() {
    this.sharedData.setUsuarioCaso(this.clienteCriar!);

    this.router.navigate(['casos-processos/criar/processo']);
  }

  editar = (id: string, processo: boolean) =>
    this.router.navigate([
      `casos-processos/editar/${processo ? 'processo' : 'caso'}/${id}`,
    ]);

  visualizar = (id: string) =>
    this.router.navigate([`casos-processos/visualizar/${id}`]);

  previewPessoa(event: Event, id: string) {
    event.preventDefault();
    this.modalService.pessoaPreview(id);
  }

  copiarProcesso(processo: string) {
    navigator.clipboard
      .writeText(processo)
      .then(() => this.toastService.Information('Processo copiado!'))
      .catch(() =>
        this.toastService.Error('Não foi possível copiar o processo!')
      );
  }
}
