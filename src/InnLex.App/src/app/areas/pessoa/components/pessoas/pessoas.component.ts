import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ConfirmationService } from 'primeng/api';
import { PagedResult } from '../../../../../core/models/paged-result.model';
import { PessoaListDto } from '../../models/pessoa-dtos';
import { PessoaService } from '../../services/pessoa.service';
import { StringHelper } from '../../../../../core/helpers/string.helpers';
import { ToastService } from '../../../../../core/services/toast.service';

@Component({
  selector: 'app-pessoas',
  standalone: true,
  imports: [TableModule, ButtonModule, RouterModule, ConfirmDialogModule],
  providers: [ConfirmationService],
  templateUrl: 'pessoas.component.html',
})
export class PessoasComponent {
  sessionKey = StringHelper.getComponentName(PessoasComponent.name);

  data: PagedResult<PessoaListDto> = new PagedResult();

  constructor(
    private router: Router, 
    private service: PessoaService,
    private confirmationService: ConfirmationService,
    private toastService: ToastService
  ) {}

  loadData(event: TableLazyLoadEvent) {
    this.service.list(event).subscribe((data) => (this.data = data));
  }

  criar = () => this.router.navigate(['contatos/criar']);

  editar = (id: string) => this.router.navigate([`contatos/editar/${id}`]);

  visualizar = (id: string) =>
    this.router.navigate([`contatos/visualizar/${id}`]);

  excluir(id: string, razaoSocial: string) {
    this.confirmationService.confirm({
      message: `Confirma a exclusão do contato "${razaoSocial}"?`,
      header: 'Confirmação',
      icon: 'fa-solid fa-triangle-exclamation',
      rejectButtonStyleClass: 'p-button-text',
      accept: () => {
        this.service.delete(id).subscribe(() => {
          this.toastService.Success('Contato excluído com sucesso!');
          this.loadData({ first: 0, rows: 10 } as TableLazyLoadEvent);
        });
      },
      reject: () => {},
    });
  }
}
