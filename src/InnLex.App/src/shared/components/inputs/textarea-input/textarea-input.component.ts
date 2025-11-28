import { CommonModule } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { CustomValidatorsHelper } from '../../../../core/helpers/custom-validators.helper';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-textarea-input',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    InputTextareaModule,
  ],
  templateUrl: 'textarea-input.component.html',
  styleUrl: 'textarea-input.component.scss',
})
export class TextareaInputComponent implements ControlValueAccessor {
  label = input.required<string>();
  placeholder = input<string>();
  rows = input(1, {
    transform: (value: number | string) => {
      const parsedNumber = parseInt(value.toString());
      return isNaN(parsedNumber) ? 1 : parsedNumber;
    },
  });
  value: string | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<string | null | undefined> = () => {};

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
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
