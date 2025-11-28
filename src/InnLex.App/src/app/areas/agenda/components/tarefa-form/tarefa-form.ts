import { FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { DateHelper } from '../../../../../core/helpers/date.helper';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { TarefaDto } from '../../models/agenda-dto';

export interface TarefaForm {
  id: FormControl<string | null>;
  descricao: FormControl<string | null>;
  data: FormControl<Date | null>;
  tipo: FormControl<number | null>;
  prioridade: FormControl<number | null>;
  recorrencia: FormControl<number | null>;
  recorrenciaFim: FormControl<Date | null>;
  casoAtendimento: FormControl<AutocompleteViewModel | null>;
  responsavel: FormControl<string | null>;
}

export class TarefaFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    dto: TarefaDto | null,
    data: Date | null = null
  ): FormGroup<TarefaForm> {
    console.log(dto);

    const form = new FormGroup<TarefaForm>({
      id: new FormControl(
        dto?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      descricao: new FormControl(dto?.descricao ?? '', [
        Validators.required,
        Validators.maxLength(500),
      ]),
      data: new FormControl(
        dto?.data != null
          ? new Date(dto?.data)
          : data == null
          ? DateHelper.currentDateWithoutHour()
          : DateHelper.removerHourFromDate(data),
        [Validators.required]
      ),
      tipo: new FormControl(dto?.tipo ?? null),
      prioridade: new FormControl(dto?.prioridade ?? 0, [Validators.required]),
      recorrencia: new FormControl(dto?.recorrencia ?? null),
      recorrenciaFim: new FormControl(dto?.recorrenciaFim ?? null),
      casoAtendimento: new FormControl(null),
      responsavel: new FormControl(dto?.responsavelId ?? null, [
        Validators.required,
      ]),
    });

    if (dto?.caso != null) {
      form.controls.casoAtendimento.setValue({
        id: dto?.caso?.id,
        nome: dto?.caso?.titulo,
        dados: null,
      });
      form.controls.casoAtendimento.disable();
    }

    if (dto?.atendimento != null) {
      form.controls.casoAtendimento.setValue({
        id: dto?.atendimento?.id,
        nome: dto?.atendimento?.assunto,
        dados: null,
      });
      form.controls.casoAtendimento.disable();
    }

    return form;
  }
}
