import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { MenuItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { MenuModule } from 'primeng/menu';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { PagedResult } from '../../../../../core/models/paged-result.model';
import { CasoListDto } from '../../models/caso-dtos';
import { CasoService } from '../../services/caso.service';
import { CasosTabelaComponent } from './casos-tabela.component';
import { StringHelper } from '../../../../../core/helpers/string.helpers';

@Component({
  selector: 'app-casos',
  standalone: true,
  imports: [
    CommonModule,
    TableModule,
    ButtonModule,
    RouterModule,
    MenuModule,
    CasosTabelaComponent,
  ],
  templateUrl: 'casos.component.html',
})
export class CasosComponent {
  sessionKey = StringHelper.getComponentName(CasosComponent.name);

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

  constructor(private router: Router, private service: CasoService) {}

  loadData(event: TableLazyLoadEvent) {
    this.service.list(event).subscribe((data) => (this.data = data));
  }

  criarCaso = () => this.router.navigate(['casos-processos/criar/caso']);

  criarProcesso = () =>
    this.router.navigate(['casos-processos/criar/processo']);
}
