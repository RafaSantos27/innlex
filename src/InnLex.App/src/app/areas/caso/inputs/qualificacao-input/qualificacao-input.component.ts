import { CommonModule } from '@angular/common';
import {
  AfterContentInit,
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  inject,
  input,
} from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { AutoCompleteModule } from 'primeng/autocomplete';
import { CustomValidatorsHelper } from '../../../../../core/helpers/custom-validators.helper';
import { AutocompleteBuscaDto } from '../../../../../core/models/autocomplete-busca-dto';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { AutocompleteViewModel } from '../../../../../core/models/autocomplete-viewmodel';
import { CasoService } from '../../../caso/services/caso.service';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-qualificacao-input',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, AutoCompleteModule],
  templateUrl: 'qualificacao-input.component.html',
  styleUrl: 'qualificacao-input.component.scss',
})
export class QualificacaoInputComponent
  implements ControlValueAccessor, AfterContentInit, AfterViewInit
{
  label = input.required<string>();
  placeholder = input<string>();
  hideLabel = input<boolean>(false);
  value: AutocompleteViewModel | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected cdRef = inject(ChangeDetectorRef);
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<AutocompleteViewModel | null | undefined> =
    () => {};
  protected casoService = inject(CasoService);

  registrosFiltrados: AutocompleteBuscaDto[] = [];

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngAfterViewInit = (): void => this.cdRef.detectChanges();

  ngAfterContentInit(): void {
    if (this.value != null) this.disabled = true;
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
    this.casoService
      .buscarQualificacao(event.query)
      .subscribe((data) => (this.registrosFiltrados = data));
  }

  registroSelecionado(value: AutocompleteBuscaDto) {
    if (this.onChange) this.onChange({ id: value.id, nome: value.nome, dados: null });
    this.disabled = true;
  }

  digitaRegistro(valor: string) {
    if (this.onChange) {
      if (valor.length > 0) this.onChange({ id: null, nome: valor, dados: null });
      else this.onChange(null);
    }
  }

  limpar() {
    if (this.onChange) this.onChange(null);

    this.value = null;
    this.disabled = false;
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
