import { FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { DateHelper } from '../../../../../core/helpers/date.helper';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { PrazoDto } from '../../models/agenda-dto';

export interface PrazoForm {
  id: FormControl<string | null>;
  titulo: FormControl<string | null>;
  dataLimite: FormControl<Date | null>;
  alerta: FormControl<number | null>;
  tipoAlerta: FormControl<number | null>;
  observacao: FormControl<string | null>;
  caso: FormControl<AutocompleteViewModel | null>;
  responsavel: FormControl<string | null>;
}

export class PrazoFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    dto: PrazoDto | null,
    data: Date | null = null
  ): FormGroup<PrazoForm> {
    const form = new FormGroup<PrazoForm>({
      id: new FormControl(
        dto?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      titulo: new FormControl(dto?.titulo ?? '', [
        Validators.required,
        Validators.maxLength(500),
      ]),
      dataLimite: new FormControl(
        dto?.dataLimite != null
          ? new Date(dto.dataLimite)
          : data == null
          ? DateHelper.currentDateWithoutHour()
          : DateHelper.removerHourFromDate(data),
        [Validators.required]
      ),
      alerta: new FormControl(dto?.alerta ?? 0, [Validators.required]),
      tipoAlerta: new FormControl(dto?.tipoAlerta ?? 0, [Validators.required]),
      observacao: new FormControl(dto?.observacao ?? '', [
        Validators.required,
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
