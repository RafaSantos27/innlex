import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { EnumService } from '../../../../../core/services/enum.service';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { DateInputComponent } from '../../../../../shared/components/inputs/date-input/date-input.component';
import { DropdownInputComponent } from '../../../../../shared/components/inputs/dropdown-input/dropdown-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { ContaService } from '../../../conta/services/conta.service';
import { ProcessoCasoAtendimentoInputComponent } from '../../inputs/processo-caso-atendimento-input/processo-caso-atendimento-input.component';
import { AddTarefaViewModel, UpdateTarefaViewModel } from '../../models/agenda-viemodels';
import { AgendaService } from '../../services/agenda.service';
import { TarefaForm, TarefaFormBuilder } from './tarefa-form';

@Component({
  selector: 'app-tarefa-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    TextareaInputComponent,
    DateInputComponent,
    ProcessoCasoAtendimentoInputComponent,
    DropdownInputComponent,
  ],
  templateUrl: 'tarefa-form.component.html',
})
export class TarefaFormComponent extends BaseFormComponent implements OnInit {
  override form: FormGroup<TarefaForm> | undefined;
  action: FormActionEnum = FormActionEnum.Create;
  responsaveis: AutocompleteDto[] = [];
  prioridades: SelectItem[] = [];
  tiposRecorrencia: SelectItem[] = [];

  constructor(
    private ref: DynamicDialogRef,
    public config: DynamicDialogConfig,
    private contaService: ContaService,
    private agendaService: AgendaService,
    private toastService: ToastService,
    private enumService: EnumService
  ) {
    super();

    this.contaService
      .responsaveis()
      .subscribe((data) => (this.responsaveis = data));

    this.enumService
      .tipoPrioridadeTarefa()
      .subscribe((data) => (this.prioridades = data));

    this.enumService
      .tipoRecorrencia()
      .subscribe((data) => (this.tiposRecorrencia = data));

    this.form = TarefaFormBuilder.buildForm(
      this.action,
      null,
      this.config.data.data
    );
  }

  ngOnInit(): void {
    if (this.config.data.id != null) {
      this.action = FormActionEnum.Edit;
      this.agendaService
        .getTarefa(this.config.data.id)
        .subscribe(
          (data) =>
            (this.form = TarefaFormBuilder.buildForm(
              this.action,
              data,
              this.config.data.data
            ))
        );
    }
  }

  casoAtendimentoSelecionado(event: AutocompleteViewModel | null | undefined) {
    if (event) {
      if ((event.dados as string) == 'Atendimento')
        this.form?.controls.tipo.setValue(1);
      else this.form?.controls.tipo.setValue(2);
    } else this.form?.controls.tipo.setValue(null);
  }

  override submit(): void {
    if (this.action == FormActionEnum.Create) {
      let viewModel: AddTarefaViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.createTarefa(viewModel).subscribe((id) => {
        this.toastService.Success('Tarefa incluída com sucesso!');
        this.ref.close(true);
      });
    }
    else {
      let viewModel: UpdateTarefaViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.updateTarefa(viewModel).subscribe((id) => {
        this.toastService.Success('Tarefa atualizada com sucesso!');
        this.ref.close(true);
      });
    }
  }

  fechar = () => this.ref.close(false);
}
