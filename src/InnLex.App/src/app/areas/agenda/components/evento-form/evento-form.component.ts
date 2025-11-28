import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import moment from 'moment';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { EnumService } from '../../../../../core/services/enum.service';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { CheckboxInputComponent } from '../../../../../shared/components/inputs/checkbox-input/checkbox-input.component';
import { DateInputComponent } from '../../../../../shared/components/inputs/date-input/date-input.component';
import { DropdownInputComponent } from '../../../../../shared/components/inputs/dropdown-input/dropdown-input.component';
import { HourInputComponent } from '../../../../../shared/components/inputs/hour-input/hour-input.component';
import { IntegerInputComponent } from '../../../../../shared/components/inputs/integer-input/integer-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { ContaService } from '../../../conta/services/conta.service';
import { ProcessoCasoAtendimentoInputComponent } from '../../inputs/processo-caso-atendimento-input/processo-caso-atendimento-input.component';
import { AddEventoViewModel, UpdateEventoViewModel } from '../../models/agenda-viemodels';
import { AgendaService } from '../../services/agenda.service';
import { EventoForm, EventoFormBuilder } from './evento-form';

@Component({
  selector: 'app-evento-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    TextInputComponent,
    DateInputComponent,
    HourInputComponent,
    ProcessoCasoAtendimentoInputComponent,
    DropdownInputComponent,
    CheckboxInputComponent,
    TextareaInputComponent,
    IntegerInputComponent,
  ],
  templateUrl: 'evento-form.component.html',
})
export class EventoFormComponent extends BaseFormComponent implements OnInit {
  override form: FormGroup<EventoForm> | undefined;
  action: FormActionEnum = FormActionEnum.Create;
  responsaveis: AutocompleteDto[] = [];
  modalidades: SelectItem[] = [];
  tiposRecorrencia: SelectItem[] = [];
  tiposAlerta: SelectItem[] = [];

  dataAnterior: boolean = false;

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
      .tipoModalidade()
      .subscribe((data) => (this.modalidades = data));
    this.enumService
      .tipoRecorrencia()
      .subscribe((data) => (this.tiposRecorrencia = data));
    this.enumService
      .tipoAlerta()
      .subscribe((data) => (this.tiposAlerta = data));

    this.form = EventoFormBuilder.buildForm(
      this.action,
      null,
      this.config.data.inicio,
      this.config.data.fim,
      this.config.data.diaTodo
    );
  }

  ngOnInit(): void {
    if (this.config.data.id != null) {
      this.action = FormActionEnum.Edit;
      this.agendaService.getEvento(this.config.data.id).subscribe((data) => {
        this.form = EventoFormBuilder.buildForm(
          this.action,
          data,
          this.config.data.inicio,
          this.config.data.fim,
          this.config.data.diaTodo
        );
      });
    }
  }

  dataSelecionada(event: any) {
    this.dataAnterior = moment(event)
      .startOf('day')
      .isBefore(moment().startOf('day'));

    if (this.dataAnterior) {
      this.form?.controls.alerta.setValue(0);
      this.form?.controls.alerta.disable();
      this.form?.controls.tipoAlerta.disable();
    } else {
      this.form?.controls.alerta.enable();
      this.form?.controls.tipoAlerta.enable();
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
      let viewModel: AddEventoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.createEvento(viewModel).subscribe((id) => {
        this.toastService.Success('Evento incluído com sucesso!');
        this.ref.close(true);
      });
    }
    else {
      let viewModel: UpdateEventoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.updateEvento(viewModel).subscribe((id) => {
        this.toastService.Success('Evento atualizado com sucesso!');
        this.ref.close(true);
      });
    }
  }

  fechar = () => this.ref.close(false);
}
