import { CommonModule } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { RadioButtonModule } from 'primeng/radiobutton';
import { CustomValidatorsHelper } from '../../../../core/helpers/custom-validators.helper';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

export interface RadioInputModel {
  label: string;
  value: any;
}

@Component({
  selector: 'app-radio-input',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RadioButtonModule],
  templateUrl: 'radio-input.component.html',
  styleUrl: 'radio-input.component.scss',
})
export class RadioInputComponent implements ControlValueAccessor {
  label = input.required<string>();
  options = input.required<RadioInputModel[]>();
  placeholder = input<string>();
  value: any | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<any | null | undefined> = () => {};

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  writeValue(value: any): void {
    this.value = value;
  }

  registerOnChange(fn: OnChangeFn<any | null | undefined>): void {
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
