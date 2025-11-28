import { CommonModule } from '@angular/common';
import { AfterContentInit, Component, inject, input } from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { AutoCompleteModule } from 'primeng/autocomplete';
import { DialogService } from 'primeng/dynamicdialog';
import { TipoPerfilEnum } from '../../../../../core/enums/tipo-perfil.enum';
import { CustomValidatorsHelper } from '../../../../../core/helpers/custom-validators.helper';
import { AutocompleteBuscaDto } from '../../../../../core/models/autocomplete-busca-dto';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { ModalService } from '../../../../../shared/services/modal.service';
import { PessoaService } from '../../services/pessoa.service';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-pessoa-input',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, AutoCompleteModule],
  providers: [DialogService, ModalService],
  templateUrl: 'pessoa-input.component.html',
  styleUrl: 'pessoa-input.component.scss',
})
export class PessoaInputComponent
  implements ControlValueAccessor, AfterContentInit
{
  label = input.required<string>();
  placeholder = input<string>();
  showEdit = input<boolean>(true);
  hideLabel = input<boolean>(false);
  value: AutocompleteViewModel | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<AutocompleteViewModel | null | undefined> =
    () => {};
  protected pessoaService = inject(PessoaService);
  protected modalService = inject(ModalService);

  registrosFiltrados: AutocompleteBuscaDto[] = [];

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngAfterContentInit(): void {
    if (this.value != null) this.disabled = true;
    else this.disabled = false;
  }

  writeValue(value: AutocompleteDto | null | undefined): void {
    this.value = value;
  }

  registerOnChange(
    fn: OnChangeFn<AutocompleteViewModel | null | undefined>
  ): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: OnTouchFn): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  filtrarRegistro(event: any) {
    this.pessoaService
      .buscarPessoa(event.query, [
        TipoPerfilEnum.Cliente,
        TipoPerfilEnum.Contato,
      ])
      .subscribe((data) => (this.registrosFiltrados = data));
  }

  private defineValor(id: string | null, nome: string | null) {
    const viewModel: AutocompleteViewModel = { id, nome, dados: null };

    if (this.onChange) this.onChange(viewModel);

    this.value = viewModel;

    this.disabled = true;
  }

  registroSelecionado = (value: AutocompleteBuscaDto) =>
    this.defineValor(value.id, value.nome);

  digitaRegistro(valor: string) {
    if (this.onChange) {
      if (valor != null && valor.length > 0)
        this.onChange({ id: null, nome: valor, dados: null });
      else this.onChange(null);
    }
  }

  limpar() {
    if (this.onChange) this.onChange(null);

    this.value = null;
    this.disabled = false;
  }

  editar() {
    this.modalService
      .pessoaForm(this.ngControl?.value?.id, this.ngControl?.value?.nome)
      .subscribe((pessoa) => {
        if (pessoa != null) this.defineValor(pessoa.id, pessoa.razaoSocial);
      });
  }

  get errors(): string | undefined {
    if (this.ngControl?.errors) {
      for (const propertyName in this.ngControl?.errors) {
        if (
          this.ngControl?.errors.hasOwnProperty(propertyName) &&
          this.ngControl.touched
        ) {
          return CustomValidatorsHelper.getErrorMsg(
            this.label(),
            propertyName,
            this.ngControl?.errors[propertyName]
          );
        }
      }
    }

    return '';
  }
}
