import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, input, OnChanges, SimpleChanges } from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { InputNumberModule } from 'primeng/inputnumber';
import { CustomValidatorsHelper } from '../../../../core/helpers/custom-validators.helper';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-moeda-input',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, InputNumberModule],
  templateUrl: 'moeda-input.component.html',
  styleUrl: 'moeda-input.component.scss',
})
export class MoedaInputComponent implements ControlValueAccessor, OnChanges {
  label = input.required<string>();
  placeholder = input<string>();
  value: number | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<number | null | undefined> = () => {};
  protected cdr = inject(ChangeDetectorRef);

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngOnChanges(changes: SimpleChanges): void {
    this.cdr.detectChanges();
  }

  writeValue(value: number): void {
    this.value = value;
  }

  registerOnChange(fn: OnChangeFn<number | null | undefined>): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: OnTouchFn): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
    this.cdr.detectChanges();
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
