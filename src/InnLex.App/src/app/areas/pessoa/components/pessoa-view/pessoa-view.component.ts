import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgxMaskPipe, NgxMaskService } from 'ngx-mask';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { TabViewModule } from 'primeng/tabview';
import { TooltipModule } from 'primeng/tooltip';
import { ToastService } from '../../../../../core/services/toast.service';
import { AtendimentosTabelaComponent } from '../../../atendimento/components/atendimentos/atendimentos-tabela..component';
import { CasosTabelaComponent } from '../../../caso/components/casos/casos-tabela.component';
import { NotaDto, PessoaDto } from '../../models/pessoa-dtos';

@Component({
  selector: 'app-pessoas-view',
  standalone: true,
  imports: [
    CommonModule,
    ButtonModule,
    TabViewModule,
    NgxMaskPipe,
    TooltipModule,
    CasosTabelaComponent,
    AtendimentosTabelaComponent,
  ],
  templateUrl: 'pessoa-view.component.html',
  styleUrl: 'pessoa-view.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PessoaViewComponent {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private mask = inject(NgxMaskService);
  private toast = inject(ToastService);

  pessoa: PessoaDto | undefined;
  notas: NotaDto[] | undefined;

  simNao: SelectItem[] = [
    { label: 'Sim', value: true },
    { label: 'Não', value: false },
  ];

  constructor() {
    this.route.data.subscribe((routeData) => {
      this.pessoa = routeData['preload']['pessoa'] as PessoaDto;
      this.notas = routeData['preload']['notas'] as NotaDto[];
    });
  }

  lista = () => this.router.navigate(['contatos']);

  editar = () => this.router.navigate([`contatos/editar/${this.pessoa?.id}`]);

  public get possuiContatos(): boolean {
    return (
      (this.pessoa?.emails.length ?? 0) > 0 ||
      (this.pessoa?.telefones.length ?? 0) > 0 ||
      (this.pessoa?.sites.length ?? 0) > 0
    );
  }

  public enderecoFormatado(id: string): string {
    let endereco = this.pessoa?.enderecos.find((x) => x.id == id);

    let enderecoTexto = '';

    if (endereco?.logradouro && endereco.numero)
      enderecoTexto += `${endereco?.logradouro}, ${endereco?.numero}`;
    else if (endereco?.logradouro) enderecoTexto += endereco?.logradouro;
    else if (endereco?.numero) enderecoTexto += endereco?.numero;

    if (endereco?.complemento)
      enderecoTexto +=
        (enderecoTexto == '' ? '' : ', ') + endereco?.complemento;

    if (endereco?.bairro)
      enderecoTexto += (enderecoTexto == '' ? '' : ' - ') + endereco?.bairro;

    if (endereco?.cidade)
      enderecoTexto += (enderecoTexto == '' ? '' : ', ') + endereco?.cidade;

    if (endereco?.uf)
      enderecoTexto += (enderecoTexto == '' ? '' : ' - ') + endereco?.uf;

    if (endereco?.cep)
      enderecoTexto +=
        (enderecoTexto == '' ? '' : ', CEP: ') +
        this.mask.applyMask(endereco?.cep, '00.000-000');

    return enderecoTexto;
  }

  copiarSenha(text: string): Promise<void> {
    this.toast.Success('Copiado!');

    return navigator.clipboard.writeText(text);
  }
}
