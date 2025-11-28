import { FormArray, FormControl, FormGroup } from '@angular/forms';
import { CustomValidatorsHelper } from '../../../core/helpers/custom-validators.helper';

export abstract class BaseFormComponent {
  form: FormGroup | undefined = new FormGroup({});

  submit(): void {}

  onSubmit(): void {
    if (this.form!.valid) {
      this.submit();
    } else {
      this.checkFormValidations(this.form!);
    }
  }

  checkFormValidations(object: FormGroup | FormArray | null): void {
    Object.keys(object!.controls).forEach((field) => {
      const control = object!.get(field);

      control?.markAsDirty();
      control?.markAsTouched();

      if (control instanceof FormGroup || control instanceof FormArray) {
        this.checkFormValidations(control);
      }
    });
  }

  getErrors(
    controlName: string,
    label: string,
    form: FormGroup | FormArray | any | null = null
  ): string | undefined {
    if (form == null) {
      form = this.form;
    }

    const control: FormControl = form.controls[controlName];

    for (const propertyName in control.errors) {
      if (control.errors.hasOwnProperty(propertyName) && control.touched) {
        return CustomValidatorsHelper.getErrorMsg(
          label,
          propertyName,
          control.errors[propertyName]
        );
      }
    }

    return '';
  }

  hasErrors(
    controlName: string,
    form: FormGroup | FormArray | any | null = null
  ): boolean {
    if (form == null) {
      form = this.form;
    }

    const control: FormControl = form.controls[controlName];

    return control.errors !== null && control.invalid && control.touched;
  }
}
