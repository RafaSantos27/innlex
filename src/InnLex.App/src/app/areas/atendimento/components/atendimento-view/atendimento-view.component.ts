import { CommonModule } from '@angular/common';
import {
  AfterViewChecked,
  Component,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { TagModule } from 'primeng/tag';
import { ToastService } from '../../../../../core/services/toast.service';
import { AtendimentoService } from '../../services/atendimento.service';

import { ConfirmationService } from 'primeng/api';
import { InputTextModule } from 'primeng/inputtext';
import { TooltipModule } from 'primeng/tooltip';
import { CheckboxInputComponent } from '../../../../../shared/components/inputs/checkbox-input/checkbox-input.component';
import { AnotacaoDto, AtendimentoDto } from '../../models/atendimento-dtos';

@Component({
  selector: 'app-atendimento-view',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    InputTextareaModule,
    InputTextModule,
    TagModule,
    TooltipModule,
    ConfirmDialogModule,
    CheckboxInputComponent,
  ],
  providers: [ConfirmationService],
  templateUrl: 'atendimento-view.component.html',
})
export class AtendimentoViewComponent implements AfterViewChecked {
  actionName: string = 'Visualizar';
  atendimento: AtendimentoDto | undefined;
  anotacoes: AnotacaoDto[] = [];

  anotacao: string = '';
  privado: boolean = false;

  indiceEdicao: number | null = null;

  anotacaoEdicao: string = '';
  privadoEdicao: boolean = false;

  @ViewChild('chatWindow') private chatWindow: ElementRef | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private atendimentoService: AtendimentoService,
    private toastService: ToastService,
    private confirmationService: ConfirmationService
  ) {
    this.route.data.subscribe((routeData) => {
      this.atendimento = routeData['preload']['atendimento'] as AtendimentoDto;
      this.anotacoes = routeData['preload']['anotacoes'] as AnotacaoDto[];
    });
  }

  ngAfterViewChecked() {
    this.scrollToBottom();
  }

  lista = () => this.router.navigate(['atendimentos']);

  editar = () =>
    this.router.navigate([`atendimentos/editar/${this.atendimento?.id}`]);

  editarAnotacao(indice: number) {
    const anotacao = this.anotacoes[indice]!;

    this.indiceEdicao = indice;

    this.anotacaoEdicao = anotacao.descricao;

    this.privadoEdicao = anotacao.privado;
  }

  cancelarEdicao() {
    const anotacao = this.anotacoes[this.indiceEdicao!]!;

    if (
      anotacao.descricao != this.anotacaoEdicao ||
      anotacao.privado != this.privadoEdicao
    ) {
      this.confirmationService.confirm({
        message: 'Descartar alterações?',
        header: 'Confirmação',
        icon: 'fa-solid fa-triangle-exclamation',
        rejectButtonStyleClass: 'p-button-text',
        accept: () => {
          this.indiceEdicao = null;
          this.anotacaoEdicao = '';
          this.privadoEdicao = false;
        },
        reject: () => {},
      });
    } else {
      this.indiceEdicao = null;
      this.anotacaoEdicao = '';
      this.privadoEdicao = false;
    }
  }

  encerrar() {
    this.confirmationService.confirm({
      message: 'Deseja continuar com o encerramento do atendimento?',
      header: 'Confirmação',
      icon: 'fa-solid fa-triangle-exclamation',
      rejectButtonStyleClass: 'p-button-text',
      accept: () => {
        this.atendimentoService
          .encerrar(this.atendimento!.id)
          .subscribe((data) => {
            this.atendimento = data;
            this.indiceEdicao = null;
            this.anotacaoEdicao = '';
            this.privadoEdicao = false;
            this.toastService.Success('Atendimento encerrado com sucesso!');
          });
      },
      reject: () => {},
    });
  }

  reabrir() {
    this.confirmationService.confirm({
      message: 'Deseja continuar com a reabertura do atendimento?',
      header: 'Confirmação',
      icon: 'fa-solid fa-triangle-exclamation',
      rejectButtonStyleClass: 'p-button-text',
      accept: () => {
        this.atendimentoService
          .reabrir(this.atendimento!.id)
          .subscribe((data) => {
            this.atendimento = data;
            this.indiceEdicao = null;
            this.anotacaoEdicao = '';
            this.privadoEdicao = false;
            this.toastService.Success('Atendimento reaberto com sucesso!');
          });
      },
      reject: () => {},
    });
  }

  salvarEdicao() {
    const anotacao = this.anotacoes[this.indiceEdicao!]!;

    if (this.anotacaoEdicao == '') {
      this.toastService.Warning('Informe a anotação!');
      return;
    }

    this.atendimentoService
      .atualizarAnotacao(anotacao!.id, this.anotacaoEdicao, this.privadoEdicao)
      .subscribe((data) => {
        this.anotacoes[this.indiceEdicao!] = data;
        this.cancelarEdicao();
        this.toastService.Success('Anotação atualizada com sucesso!');
      });
  }

  enviar() {
    if (this.anotacao == '') {
      this.toastService.Warning('Informe a anotação!');
      return;
    }

    this.atendimentoService
      .adicionarAnotacao(this.atendimento!.id, this.anotacao, this.privado)
      .subscribe((data) => {
        this.anotacoes.push(data);
        this.scrollToBottom();
        this.anotacao = '';
        this.toastService.Success('Anotação adicionada com sucesso!');
      });
  }

  break = (text: string) => text.replace('\n', '<br>');

  scrollToBottom(): void {
    try {
      this.chatWindow!.nativeElement.scrollTop =
        this.chatWindow!.nativeElement.scrollHeight;
    } catch (err) {}
  }
}
