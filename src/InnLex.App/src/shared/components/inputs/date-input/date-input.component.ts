import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, input, Output } from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { CalendarModule } from 'primeng/calendar';
import { CustomValidatorsHelper } from '../../../../core/helpers/custom-validators.helper';
import moment from 'moment';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-date-input',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, CalendarModule],
  templateUrl: 'date-input.component.html',
  styleUrl: 'date-input.component.scss',
})
export class DateInputComponent implements ControlValueAccessor {
  label = input.required<string>();
  placeholder = input<string>();
  value: Date | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<Date | null | undefined> = () => {};

  @Output() onDateSelected = new EventEmitter<Date | null | undefined>();

  @Output() onDateBlur = new EventEmitter<Date | null | undefined>();
  
  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  writeValue(value: Date): void {
    this.value = value;
  }

  registerOnChange(fn: OnChangeFn<Date | null | undefined>): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: OnTouchFn): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  onDateSelect(event: Date) {
    const data = moment(event);

    if (data.isValid()) {
      if (this.onChange) this.onChange(event);

      this.onDateSelected.emit(event);
    }
  }

  onBlur(event: any) {
    if (event.value.length != 10) {
      this.onDateBlur.emit(null);
      return;
    }

    const data = moment(event.value, 'DD/MM/YYYY');

    if (data.isValid()) {
      this.onDateBlur.emit(event.value);
      return;
    }

    this.onDateBlur.emit(null);
  }

  applyDateMask(event: KeyboardEvent) {
    const key = event.key;
    const input = event.target as HTMLInputElement;
    const currentValue = input.value;
    const selectionStart = input.selectionStart || 0;
    const selectionEnd = input.selectionEnd || 0;

    if (this.isControlKey(event)) return;

    if (!/[0-9]/.test(key)) {
      event.preventDefault();
      return;
    }

    if (
      currentValue.length >= 10 &&
      !this.isSelectionAll(selectionStart, selectionEnd)
    ) {
      event.preventDefault();
      return;
    }

    if (!this.isValidInput(key, currentValue, selectionStart)) {
      event.preventDefault();
      return;
    }

    if (selectionStart === 2 || selectionStart === 5) {
      input.value = currentValue + '/' + key;
      event.preventDefault();
    }
  }

  isControlKey(event: KeyboardEvent): boolean {
    const controlKeys = [
      'Backspace',
      'Delete',
      'ArrowLeft',
      'ArrowRight',
      'Tab',
    ];
    const isShortcutKey =
      (event.ctrlKey || event.metaKey) &&
      ['a', 'c', 'v', 'x'].includes(event.key.toLowerCase());
    const isHomeEnd =
      event.shiftKey && (event.key === 'Home' || event.key === 'End');

    return controlKeys.includes(event.key) || isShortcutKey || isHomeEnd;
  }

  isSelectionAll(selectionStart: number, selectionEnd: number): boolean {
    return selectionStart === 0 && selectionEnd === 10;
  }

  isValidInput(key: string, currentValue: string, position: number): boolean {
    const isDigit = /\d/.test(key);

    if (position === 0 && isDigit && parseInt(key, 10) > 3) return false;
    if (position === 1 && isDigit && parseInt(currentValue[0] + key, 10) > 31)
      return false;

    if (position === 3 && isDigit && parseInt(key, 10) > 1) return false;
    if (position === 4 && isDigit && parseInt(currentValue[3] + key, 10) > 12)
      return false;

    if (position >= 6 && position <= 9 && !isDigit) return false;

    return true;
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
