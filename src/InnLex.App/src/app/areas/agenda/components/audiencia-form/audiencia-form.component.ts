import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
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
import { HourInputComponent } from '../../../../../shared/components/inputs/hour-input/hour-input.component';
import { IntegerInputComponent } from '../../../../../shared/components/inputs/integer-input/integer-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { ProcessoCasoInputComponent } from '../../../caso/inputs/processo-caso-input/processo-caso-input.component';
import { ContaService } from '../../../conta/services/conta.service';
import { AddAudienciaViewModel, UpdateAudienciaViewModel } from '../../models/agenda-viemodels';
import { AgendaService } from '../../services/agenda.service';
import { AudienciaForm, AudienciaFormBuilder } from './audiencia-form';
import moment from 'moment';

@Component({
  selector: 'app-audiencia-form',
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
    HourInputComponent,
    IntegerInputComponent,
  ],
  templateUrl: 'audiencia-form.component.html',
})
export class AudienciaFormComponent
  extends BaseFormComponent
  implements OnInit
{
  override form: FormGroup<AudienciaForm> | undefined;
  action: FormActionEnum = FormActionEnum.Create;
  responsaveis: AutocompleteDto[] = [];
  modalidades: SelectItem[] = [];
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
      .tipoAlerta()
      .subscribe((data) => (this.tiposAlerta = data));

    this.form = AudienciaFormBuilder.buildForm(
      this.action,
      null,
      this.config.data.data
    );
  }

  ngOnInit(): void {
    if (this.config.data.id != null) {
      this.action = FormActionEnum.Edit;
      this.agendaService.getAudiencia(this.config.data.id).subscribe((data) => {
        this.form = AudienciaFormBuilder.buildForm(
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
      let viewModel: AddAudienciaViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.createAudiencia(viewModel).subscribe((id) => {
        this.toastService.Success('Audiência incluída com sucesso!');
        this.ref.close(true);
      });
    }
    else {
      let viewModel: UpdateAudienciaViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.agendaService.updateAudiencia(viewModel).subscribe((id) => {
        this.toastService.Success('Audiência atualizada com sucesso!');
        this.ref.close(true);
      });
    }
  }

  fechar = () => this.ref.close(false);
}
