import { FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { DateHelper } from '../../../../../core/helpers/date.helper';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { EventoDto } from '../../models/agenda-dto';

export interface EventoForm {
  id: FormControl<string | null>;
  titulo: FormControl<string | null>;
  dataInicio: FormControl<Date | null>;
  horaInicio: FormControl<Date | null>;
  dataFim: FormControl<Date | null>;
  horaFim: FormControl<Date | null>;
  diaTodo: FormControl<boolean | null>;
  enderecoLocal: FormControl<string | null>;
  modalidade: FormControl<number | null>;
  alerta: FormControl<number | null>;
  tipoAlerta: FormControl<number | null>;
  observacao: FormControl<string | null>;
  tipo: FormControl<number | null>;
  casoAtendimento: FormControl<AutocompleteViewModel | null>;
  responsavel: FormControl<string | null>;
}

export class EventoFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    dto: EventoDto | null = null,
    inicio: Date | null = null,
    fim: Date | null = null,
    diaTodo: boolean = false
  ): FormGroup<EventoForm> {
    const form = new FormGroup<EventoForm>({
      id: new FormControl(
        dto?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      titulo: new FormControl(dto?.titulo ?? '', [
        Validators.required,
        Validators.maxLength(500),
      ]),
      dataInicio: new FormControl(
        dto?.dataInicio != null
          ? new Date(dto?.dataInicio)
          : inicio == null
          ? DateHelper.currentDateWithoutHour()
          : DateHelper.removerHourFromDate(inicio),
        [Validators.required]
      ),
      horaInicio: new FormControl(
        dto?.horaInicio != null
          ? new Date(dto?.horaInicio)
          : inicio ?? new Date(),
        [Validators.required]
      ),
      dataFim: new FormControl(
        dto?.dataFim != null
          ? new Date(dto.dataFim)
          : fim == null
          ? DateHelper.currentDateWithoutHour()
          : DateHelper.removerHourFromDate(fim),
        [Validators.required]
      ),
      horaFim: new FormControl(
        dto?.horaFim != null ? new Date(dto.horaFim) : fim ?? new Date(),
        [Validators.required]
      ),
      diaTodo: new FormControl(dto?.diaTodo ?? diaTodo, [Validators.required]),
      enderecoLocal: new FormControl(dto?.enderecoLocal ?? '', [
        Validators.maxLength(150),
      ]),
      modalidade: new FormControl(dto?.modalidade ?? null),
      alerta: new FormControl(dto?.alerta ?? 0, [Validators.required]),
      tipoAlerta: new FormControl(dto?.tipoAlerta ?? 0, [Validators.required]),
      observacao: new FormControl(dto?.observacao ?? '', [
        Validators.maxLength(2000),
      ]),
      tipo: new FormControl(dto?.tipo ?? null),
      casoAtendimento: new FormControl(null),
      responsavel: new FormControl(dto?.responsavelId ?? null, [
        Validators.required,
      ]),
    });

    if (dto?.caso != null) {
      form.controls.casoAtendimento.setValue({
        id: dto.caso.id,
        nome: dto.caso.titulo,
        dados: null,
      });
      form.controls.casoAtendimento.disable();
    }

    if (dto?.atendimento != null) {
      form.controls.casoAtendimento.setValue({
        id: dto.atendimento.id,
        nome: dto.atendimento.assunto,
        dados: null,
      });
      form.controls.casoAtendimento.disable();
    }

    return form;
  }
}
