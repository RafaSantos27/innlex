import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import {
  CasoClienteDto,
  CasoDto,
  CasoEnvolvidoDto,
} from '../../models/caso-dtos';
import { CasoFormEnum } from './caso-form.enum';

export interface CasoForm {
  id: FormControl<string | null>;
  processo: FormControl<boolean | null>;
  pasta: FormControl<AutocompleteViewModel | null>;
  clientes: FormArray<FormGroup<CasoFormCliente>>;
  envolvidos: FormArray<FormGroup<CasoFormEnvolvido>>;
  titulo: FormControl<string | null>;
  descricao: FormControl<string | null>;
  observacao: FormControl<string | null>;
  tipoAcesso: FormControl<number | null | undefined>;
  responsavel: FormControl<string | null>;
  tipoInstancia: FormControl<number | null | undefined>;
  numero: FormControl<string | null>;
  juizo: FormControl<number | null | undefined>;
  vara: FormControl<AutocompleteViewModel | null>;
  foro: FormControl<AutocompleteViewModel | null>;
  acao: FormControl<AutocompleteViewModel | null>;
  link: FormControl<string | null>;
  valorCausa: FormControl<number | null | undefined>;
  dataDistribuicao: FormControl<Date | null | undefined>;
  valorCondenacao: FormControl<number | null | undefined>;
}

export interface CasoFormCliente {
  pessoa: FormControl<AutocompleteViewModel | null>;
  qualificacao: FormControl<AutocompleteViewModel | null>;
}

export interface CasoFormEnvolvido {
  pessoa: FormControl<AutocompleteViewModel | null>;
  qualificacao: FormControl<AutocompleteViewModel | null>;
}

export class CasoFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    caso: CasoDto | undefined,
    type: CasoFormEnum
  ): FormGroup<CasoForm> {
    const form = new FormGroup<CasoForm>({
      id: new FormControl(
        caso?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      processo: new FormControl(type == CasoFormEnum.Processo, [
        Validators.required,
      ]),
      pasta: new FormControl(caso?.pasta as AutocompleteViewModel),
      clientes: new FormArray<FormGroup<CasoFormCliente>>(
        [],
        Validators.required
      ),
      envolvidos: new FormArray<FormGroup<CasoFormEnvolvido>>([]),
      titulo: new FormControl(caso?.titulo ?? '', [
        Validators.required,
        Validators.maxLength(150),
      ]),
      descricao: new FormControl(caso?.descricao ?? ''),
      observacao: new FormControl(caso?.observacao ?? ''),
      tipoAcesso: new FormControl(caso?.tipoAcesso ?? 1),
      responsavel: new FormControl(caso?.responsavelId ?? '', [
        Validators.required,
      ]),
      tipoInstancia: new FormControl(caso?.tipoInstancia),
      numero: new FormControl(caso?.numero ?? ''),
      juizo: new FormControl(caso?.juizo),
      vara: new FormControl(caso?.vara as AutocompleteViewModel),
      foro: new FormControl(caso?.foro as AutocompleteViewModel),
      acao: new FormControl(caso?.acao as AutocompleteViewModel),
      link: new FormControl(caso?.link ?? ''),
      valorCausa: new FormControl(caso?.valorCausa),
      dataDistribuicao: new FormControl(caso?.dataDistribuicao),
      valorCondenacao: new FormControl(caso?.valorCondenacao),
    });

    if (caso != null && caso.clientes?.length > 0)
      caso.clientes?.forEach((cliente) => this.addCliente(form, cliente));
    else this.addCliente(form, null);

    if (caso != null && (caso.envolvidos ?? []).length > 0)
      caso.envolvidos?.forEach((envolvido) =>
        this.addEnvolvido(form, envolvido)
      );
    else this.addEnvolvido(form, null);

    if (action == FormActionEnum.Edit) {
      form.controls.clientes.controls.forEach((x) => {
        x.controls.pessoa.disable();

        if ((x.controls?.qualificacao.value ?? '') != '')
          x.controls.qualificacao.disable();
      });

      form.controls.envolvidos.controls.forEach((x) => {
        x.controls.pessoa.disable();

        if ((x.controls?.qualificacao.value ?? '') != '')
          x.controls.qualificacao.disable();
      });
    }

    return form;
  }

  public static addCliente(
    form: FormGroup<CasoForm>,
    model: CasoClienteDto | Partial<CasoClienteDto> | null
  ) {
    return form.controls.clientes.push(
      new FormGroup<CasoFormCliente>({
        pessoa: new FormControl<AutocompleteViewModel | null>(
          model != null
            ? { id: model.pessoa?.id, nome: model.pessoa?.razaoSocial, dados: null }
            : null,
          [Validators.required]
        ),
        qualificacao: new FormControl<AutocompleteViewModel | null>(
          model?.qualificacao as AutocompleteViewModel
        ),
      })
    );
  }

  public static removeCliente(form: FormGroup<CasoForm>, indice: number) {
    form.controls.clientes.removeAt(indice);
  }

  public static addEnvolvido(
    form: FormGroup<CasoForm>,
    model: CasoEnvolvidoDto | null
  ) {
    return form.controls.envolvidos.push(
      new FormGroup<CasoFormEnvolvido>({
        pessoa: new FormControl<AutocompleteViewModel | null>(
          model != null
            ? { id: model.qualificacao?.id, nome: model.qualificacao?.nome, dados: null }
            : null
        ),
        qualificacao: new FormControl<AutocompleteViewModel | null>(
          model?.qualificacao as AutocompleteViewModel
        ),
      })
    );
  }

  public static removeEnvolvido(form: FormGroup<CasoForm>, indice: number) {
    form.controls.envolvidos.removeAt(indice);
  }
}
