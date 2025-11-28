import { FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { DateHelper } from '../../../../../core/helpers/date.helper';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { AudienciaDto } from '../../models/agenda-dto';

export interface AudienciaForm {
  id: FormControl<string | null>;
  titulo: FormControl<string | null>;
  data: FormControl<Date | null>;
  horaInicio: FormControl<Date | null>;
  horaFim: FormControl<Date | null>;
  alerta: FormControl<number | null>;
  tipoAlerta: FormControl<number | null>;
  forum: FormControl<string | null>;
  sala: FormControl<string | null>;
  enderecoLocal: FormControl<string | null>;
  modalidade: FormControl<number | null>;
  observacao: FormControl<string | null>;
  caso: FormControl<AutocompleteViewModel | null>;
  responsavel: FormControl<string | null>;
}

export interface AddAudienciaViewModel {
  titulo: string;
  data: Date;
  horaInicio: Date;
  horaFim: Date;
  alerta: number;
  tipoAlerta: number;
  forum: string | null;
  sala: string | null;
  enderecoLocal: string | null;
  modalidade: number | null;
  observacao: string;
  caso: AutocompleteViewModel | null;
  responsavel: string;
}

export class AudienciaFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    dto: AudienciaDto | null = null,
    data: Date | null = null
  ): FormGroup<AudienciaForm> {
    const form = new FormGroup<AudienciaForm>({
      id: new FormControl(
        dto?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      titulo: new FormControl(dto?.titulo ?? '', [
        Validators.required,
        Validators.maxLength(500),
      ]),
      data: new FormControl(
        dto?.data != null
          ? new Date(dto.data)
          : (data == null
          ? DateHelper.currentDateWithoutHour()
          : DateHelper.removerHourFromDate(data)),
        [Validators.required]
      ),
      horaInicio: new FormControl(
        dto?.horaInicio != null ? new Date(dto.horaInicio) : (data ?? new Date()),
        [Validators.required]
      ),
      horaFim: new FormControl(
        dto?.horaFim != null ? new Date(dto.horaFim) : (data ?? new Date()),
        [Validators.required]
      ),
      alerta: new FormControl(dto?.alerta ?? 0, [Validators.required]),
      tipoAlerta: new FormControl(dto?.tipoAlerta ?? 0, [Validators.required]),
      forum: new FormControl(dto?.forum ?? '', [Validators.maxLength(150)]),
      sala: new FormControl(dto?.sala ?? '', [Validators.maxLength(50)]),
      enderecoLocal: new FormControl(dto?.enderecoLocal ?? '', [
        Validators.maxLength(150),
      ]),
      modalidade: new FormControl(dto?.modalidade ?? null),
      observacao: new FormControl(dto?.observacao ?? '', [
        Validators.maxLength(2000),
      ]),
      caso: new FormControl(null, [Validators.required]),
      responsavel: new FormControl(dto?.responsavelId ?? null, [
        Validators.required,
      ]),
    });

    if (dto?.caso != null) {
      form.controls.caso.setValue({
        id: dto.caso.id,
        nome: dto.caso.titulo,
        dados: null,
      });
      form.controls.caso.disable();
    }

    return form;
  }
}
