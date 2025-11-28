import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import {
  AnotacaoDto,
  AtendimentoClienteDto,
  AtendimentoDto,
} from '../../models/atendimento-dtos';

export interface AtendimentoForm {
  id: FormControl<string | null>;
  clientes: FormArray<FormControl<AutocompleteViewModel | null>>;
  assunto: FormControl<string | null>;
  anotacao: FormControl<string | null>;
  privado: FormControl<boolean | null>;
  prioridade: FormControl<number | null>;
  caso: FormControl<AutocompleteViewModel | null>;
}

export interface AtendimentoClienteForm {
  pessoaId: FormControl<string | null>;
  pessoa: FormControl<string | null>;
}

export class AtendimentoFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    atendimento: AtendimentoDto | undefined,
    primeiraAnotacao: AnotacaoDto | undefined
  ): FormGroup<AtendimentoForm> {
    const form = new FormGroup<AtendimentoForm>({
      id: new FormControl(
        atendimento?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      clientes: new FormArray<FormControl<AutocompleteViewModel | null>>(
        [],
        [Validators.required]
      ),
      assunto: new FormControl(atendimento?.assunto ?? '', [
        Validators.required,
        Validators.maxLength(150),
      ]),
      anotacao: new FormControl(primeiraAnotacao?.descricao ?? '', [
        Validators.required,
        Validators.maxLength(8000),
      ]),
      privado: new FormControl(primeiraAnotacao?.privado ?? false, [Validators.required]),
      prioridade: new FormControl(atendimento?.prioridade ?? 0, [
        Validators.required,
      ]),
      caso: new FormControl(
        atendimento?.caso != null
          ? {
              id: atendimento?.caso?.id,
              nome: atendimento?.caso?.titulo,
              dados: null
            }
          : null
      ),
    });

    if ((atendimento?.atendimentoClientes ?? []).length > 0)
      atendimento?.atendimentoClientes?.forEach((cliente) =>
        this.addCliente(form, cliente)
      );
    else this.addCliente(form, null);

    return form;
  }

  public static addCliente(
    form: FormGroup<AtendimentoForm>,
    model: AtendimentoClienteDto | null
  ) {
    form.controls.clientes.push(
      new FormControl<AutocompleteViewModel | null>(
        model ? { id: model?.id, nome: model?.razaoSocial, dados: null } : null,
        Validators.required
      )
    );
  }
}
