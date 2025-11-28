import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  inject,
  input,
  OnChanges,
  Output,
  SimpleChanges,
} from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { NgxMaskDirective } from 'ngx-mask';
import { InputTextModule } from 'primeng/inputtext';
import { CustomValidatorsHelper } from '../../../../core/helpers/custom-validators.helper';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-masked-text-input',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    InputTextModule,
    NgxMaskDirective,
  ],
  templateUrl: 'masked-text-input.component.html',
  styleUrl: 'masked-text-input.component.scss',
})
export class MaskedTextInputComponent
  implements ControlValueAccessor, OnChanges
{
  label = input.required<string>();
  mask = input.required<string>();
  placeholder = input<string>();
  value: string | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<string | null | undefined> = () => {};
  protected cdr = inject(ChangeDetectorRef);

  @Output() lostfocus = new EventEmitter<string | null | undefined>();

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngOnChanges(changes: SimpleChanges): void {
    this.cdr.detectChanges();
  }

  writeValue(value: string): void {
    this.value = value;
  }

  registerOnChange(fn: OnChangeFn<string | null | undefined>): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: OnTouchFn): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
    this.cdr.detectChanges();
  }

  handleFocusout = (): void => this.lostfocus.emit(this.value);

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
