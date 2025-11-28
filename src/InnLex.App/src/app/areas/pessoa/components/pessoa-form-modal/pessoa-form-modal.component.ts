import { CommonModule } from '@angular/common';
import { Component, ViewChild } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { PessoaDto } from '../../models/pessoa-dtos';
import { PessoaFormComponent } from '../pessoa-form/pessoa-form.component';

@Component({
  selector: 'app-pessoas-form-modal',
  standalone: true,
  imports: [CommonModule, ButtonModule, PessoaFormComponent],
  templateUrl: 'pessoa-form-modal.component.html',
})
export class PessoaFormModalComponent {
  @ViewChild(PessoaFormComponent) form?: PessoaFormComponent;

  constructor(
    private ref: DynamicDialogRef,
    public config: DynamicDialogConfig
  ) {}

  pessoaCadastrada = (pessoa: PessoaDto | null) => this.ref.close(pessoa);

  salvar() {
    if (this.form) this.form.validateAndSubmit();
  }

  fechar = () => this.ref.close(null);
}
