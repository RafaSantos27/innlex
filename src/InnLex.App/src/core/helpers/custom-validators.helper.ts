import {
  AbstractControl,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';

export class CustomValidatorsHelper {
  static email(control: AbstractControl): ValidationErrors | null {
    if (control.value == null) return null;

    const re =
      /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;

    if (!re.test(control.value)) return { email: true };

    return null;
  }

  static cpf(control: AbstractControl): ValidationErrors | null {
    if (control.value == null) return null;

    if (control.value === '') return null;

    const cpf = control.value.replace(/[^0-9]/g, '');

    if (cpf.length !== 11) return { cpf: true };

    if (
      !cpf ||
      cpf.length !== 11 ||
      cpf === '00000000000' ||
      cpf === '11111111111' ||
      cpf === '22222222222' ||
      cpf === '33333333333' ||
      cpf === '44444444444' ||
      cpf === '55555555555' ||
      cpf === '66666666666' ||
      cpf === '77777777777' ||
      cpf === '88888888888' ||
      cpf === '99999999999'
    )
      return { cpf: true };

    let sum = 0;
    let rest = 0;

    for (let i = 1; i <= 9; i++) {
      sum = sum + parseInt(cpf.substring(i - 1, i), 10) * (11 - i);
      rest = (sum * 10) % 11;
    }

    if (rest === 10 || rest === 11) rest = 0;

    if (rest !== parseInt(cpf.substring(9, 10), 10)) return { cpf: true };

    sum = 0;

    for (let i = 1; i <= 10; i++) {
      sum = sum + parseInt(cpf.substring(i - 1, i), 10) * (12 - i);
      rest = (sum * 10) % 11;
    }

    if (rest === 10 || rest === 11) rest = 0;

    if (rest !== parseInt(cpf.substring(10, 11), 10)) return { cpf: true };

    return null;
  }

  static cnpj(control: AbstractControl): ValidationErrors | null {
    if (control.value == null) return null;

    const cnpj = control.value.replace(/[^0-9]/g, '');

    if (cnpj.length !== 14) return { cnpj: true };

    if (
      !cnpj ||
      cnpj.length !== 14 ||
      cnpj === '00000000000000' ||
      cnpj === '11111111111111' ||
      cnpj === '22222222222222' ||
      cnpj === '33333333333333' ||
      cnpj === '44444444444444' ||
      cnpj === '55555555555555' ||
      cnpj === '66666666666666' ||
      cnpj === '77777777777777' ||
      cnpj === '88888888888888' ||
      cnpj === '99999999999999'
    )
      return { cnpj: true };

    let length = cnpj.length - 2;
    let numbers = cnpj.substring(0, length);
    const digits = cnpj.substring(length);
    let sum = 0;
    let pos = length - 7;

    for (let i = length; i >= 1; i--) {
      sum += numbers.charAt(length - i) * pos--;

      if (pos < 2) pos = 9;
    }

    let result = sum % 11 < 2 ? 0 : 11 - (sum % 11);

    if (result !== parseInt(digits.charAt(0), 0)) return { cnpj: true };

    length = length + 1;
    numbers = cnpj.substring(0, length);
    sum = 0;
    pos = length - 7;

    for (let i = length; i >= 1; i--) {
      sum += numbers.charAt(length - i) * pos--;

      if (pos < 2) pos = 9;
    }

    result = sum % 11 < 2 ? 0 : 11 - (sum % 11);

    if (result !== parseInt(digits.charAt(1), 0)) return { cnpj: true };

    return null;
  }

  static compare(attributeName: string, fieldName: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (attributeName == null)
        throw new Error('É necessário informar um campo.');

      if (!control.root || !(control.root as FormGroup).controls) return null;

      const field = (control.root as FormGroup).get(attributeName);

      if (!field) throw new Error('É necessário informar um campo válido.');

      return field.value != control.value ? { compare: fieldName } : null;
    };
  }

  static getErrorMsg(
    fieldName: string,
    validatorName: string,
    validatorValue?: any
  ): string | undefined {
    const config: Map<string, string> = new Map([
      ['required', `${fieldName} é obrigatório.`],
      ['min', `${fieldName} deve ser maior ou igual a ${validatorValue.min}.`],
      ['max', `${fieldName} deve ser menor ou igual a ${validatorValue.max}.`],
      ['minlength', `${fieldName} precisa ter no mínimo ${validatorValue.requiredLength} caracteres.`],
      ['maxlength', `${fieldName} precisa ter no máximo ${validatorValue.requiredLength} caracteres.`],
      ['email', 'E-mail inválido!'],
      ['cpf', 'CPF inválido'],
      ['cnpj', 'CNPJ inválido'],
      ['compare', validatorValue === '' ? `${fieldName} não confere.` : `${fieldName} e ${validatorValue} devem ser iguais.`],
    ]);

    return config.get(validatorName);
  }
}
