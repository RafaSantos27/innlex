import { CommonModule } from '@angular/common';
import {
  AfterViewChecked,
  ChangeDetectorRef,
  Component,
  EventEmitter,
  inject,
  input,
  Output,
} from '@angular/core';
import {
  ControlValueAccessor,
  FormsModule,
  NgControl,
  ReactiveFormsModule,
} from '@angular/forms';
import { DropdownModule } from 'primeng/dropdown';
import { CustomValidatorsHelper } from '../../../../core/helpers/custom-validators.helper';

type OnChangeFn<T> = (value: T) => void;
type OnTouchFn = () => void;

@Component({
  selector: 'app-dropdown-input',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, DropdownModule],
  templateUrl: 'dropdown-input.component.html',
  styleUrl: 'dropdown-input.component.scss',
})
export class DropdownInputComponent
  implements ControlValueAccessor, AfterViewChecked
{
  label = input.required<string>();
  options = input.required<any[] | undefined>();
  dataKey = input<string>('key');
  optionValue = input<string>('value');
  optionLabel = input<string>('label');
  autoDisplayFirst = input<boolean>(false);
  placeholder = input<string>();
  value: string | null | undefined;
  disabled: boolean = false;

  protected ngControl = inject(NgControl, { optional: true });
  protected cdRef = inject(ChangeDetectorRef);
  protected onTouched?: OnTouchFn = () => {};
  protected onChange?: OnChangeFn<string | null | undefined> = () => {};

  @Output() onchange = new EventEmitter<string | null | undefined>();

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngAfterViewChecked() {
    this.cdRef.detectChanges();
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

  handleChange(event: any): void {
    this.value = event.value;
    if (this.onChange) this.onChange(this.value);
    this.onchange.emit(this.value);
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
