import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NgxMaskPipe, NgxMaskService } from 'ngx-mask';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { forkJoin } from 'rxjs';
import { EnumService } from '../../../../../core/services/enum.service';
import { PessoaDto } from '../../models/pessoa-dtos';
import { PessoaService } from '../../services/pessoa.service';

@Component({
  selector: 'app-pessoas-prevview',
  standalone: true,
  imports: [CommonModule, ButtonModule, NgxMaskPipe],
  templateUrl: 'pessoa-preview.component.html',
})
export class PessoaPreviewComponent {
  pessoa: PessoaDto | null = null;
  tipoTelefone: SelectItem[] = [];
  tipoEmail: SelectItem[] = [];
  tipoEndereco: SelectItem[] = [];

  constructor(
    private ref: DynamicDialogRef,
    private config: DynamicDialogConfig,
    private enumService: EnumService,
    private pessoaService: PessoaService,
    private mask: NgxMaskService,
    private router: Router
  ) {}

  ngOnInit(): void {
    forkJoin([
      this.enumService.tipoTelefone(),
      this.enumService.tipoEmail(),
      this.enumService.tipoEndereco(),
    ]).subscribe((responsens) => {
      this.tipoTelefone = responsens[0];
      this.tipoEmail = responsens[1];
      this.tipoEndereco = responsens[2];
    });

    this.pessoaService
      .get(this.config.data)
      .subscribe((pessoa) => (this.pessoa = pessoa));
  }

  public get possuiContatos(): boolean {
    return (
      (this.pessoa?.emails.length ?? 0) > 0 ||
      (this.pessoa?.telefones.length ?? 0) > 0 ||
      (this.pessoa?.sites.length ?? 0) > 0
    );
  }

  public tipoEmailTexto = (tipoEmail: number | undefined): string =>
    this.tipoEmail.find((x) => x.value == tipoEmail)?.label as string;

  public tipoTelefoneTexto = (tipoTelefone: number | undefined): string =>
    this.tipoTelefone.find((x) => x.value == tipoTelefone)?.label as string;

  public enderecoFormatado(id: string): string {
    let endereco = this.pessoa?.enderecos.find((x) => x.id == id);

    let enderecoTexto = '';

    if (endereco?.logradouro && endereco.numero)
      enderecoTexto += `${endereco?.logradouro}, ${endereco?.numero}`;
    else if (endereco?.logradouro) enderecoTexto += endereco?.logradouro;
    else if (endereco?.numero) enderecoTexto += endereco?.numero;

    if (endereco?.complemento)
      enderecoTexto +=
        enderecoTexto == '' ? '' : ', ' + `${endereco?.complemento}`;

    if (endereco?.bairro)
      enderecoTexto += enderecoTexto == '' ? '' : ' - ' + `${endereco?.bairro}`;

    if (endereco?.cidade)
      enderecoTexto += enderecoTexto == '' ? '' : ', ' + `${endereco?.cidade}`;

    if (endereco?.uf)
      enderecoTexto += enderecoTexto == '' ? '' : ' - ' + `${endereco?.uf}`;

    if (endereco?.cep)
      enderecoTexto +=
        enderecoTexto == ''
          ? ''
          : ', CEP: ' + `${this.mask.applyMask(endereco?.cep, '00.000-000')}`;

    return enderecoTexto;
  }

  visualizar() {
    this.router.navigate([`contatos/visualizar/${this.pessoa?.id}`]);
    this.fechar();
  }

  editar() {
    this.router.navigate([`contatos/editar/${this.pessoa?.id}`]);
    this.fechar();
  }

  fechar = () => this.ref.close();
}
