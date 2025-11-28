import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import moment from 'moment';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { EnumService } from '../../../../../core/services/enum.service';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { DateInputComponent } from '../../../../../shared/components/inputs/date-input/date-input.component';
import { DropdownInputComponent } from '../../../../../shared/components/inputs/dropdown-input/dropdown-input.component';
import { IntegerInputComponent } from '../../../../../shared/components/inputs/integer-input/integer-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { ProcessoCasoInputComponent } from '../../../caso/inputs/processo-caso-input/processo-caso-input.component';
import { ContaService } from '../../../conta/services/conta.service';
import {
  AddPrazoViewModel,
  UpdatePrazoViewModel,
} from '../../models/agenda-viemodels';
import { AgendaService } from '../../services/agenda.service';
import { PrazoForm, PrazoFormBuilder } from './prazo-form';

@Component({
  selector: 'app-prazo-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    TextareaInputComponent,
    TextInputComponent,
    DateInputComponent,
    ProcessoCasoInputComponent,
    DropdownInputComponent,
    IntegerInputComponent,
  ],
  templateUrl: 'prazo-form.component.html',
})
export class PrazoFormComponent extends BaseFormComponent implements OnInit {
  override form: FormGroup<PrazoForm> | undefined;
  action: FormActionEnum = FormActionEnum.Create;
  responsaveis: AutocompleteDto[] = [];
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
      .tipoAlerta()
      .subscribe((data) => (this.tiposAlerta = data));

    this.form = PrazoFormBuilder.buildForm(
      this.action,
      null,
      this.config.data.data
    );
  }

  ngOnInit(): void {
    if (this.config.data.id != null) {
      this.action = FormActionEnum.Edit;
      this.agendaService.getPrazo(this.config.data.id).subscribe((data) => {
        this.form = PrazoFormBuilder.buildForm(
          this.action,
          data,
          this.config.data.data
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

  override submit(): void {
    if (this.action == FormActionEnum.Create) {
      let viewModel: AddPrazoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.createPrazo(viewModel).subscribe((id) => {
        this.toastService.Success('Prazo incluído com sucesso!');
        this.ref.close(true);
      });
    } else {
      let viewModel: UpdatePrazoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.updatePrazo(viewModel).subscribe((id) => {
        this.toastService.Success('Prazo atualizado com sucesso!');
        this.ref.close(true);
      });
    }
  }

  fechar = () => this.ref.close(false);
}
