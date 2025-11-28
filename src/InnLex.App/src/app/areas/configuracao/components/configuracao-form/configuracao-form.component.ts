import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CustomValidatorsHelper } from '../../../../../core/helpers/custom-validators.helper';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { CheckboxInputComponent } from '../../../../../shared/components/inputs/checkbox-input/checkbox-input.component';
import { IntegerInputComponent } from '../../../../../shared/components/inputs/integer-input/integer-input.component';
import { MaskedTextInputComponent } from '../../../../../shared/components/inputs/masked-text-input/masked-text-input.component';
import { PasswordInputComponent } from '../../../../../shared/components/inputs/password-input/password-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { ConfiguracaoDto } from '../../models/configuracao-dtos';
import { UpdateConfiguracaoViewModel } from '../../models/configuracao-viewmodels';
import { ConfiguracaoService } from '../../services/configuracao.service';

@Component({
  selector: 'app-configuracao-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    TextInputComponent,
    MaskedTextInputComponent,
    PasswordInputComponent,
    IntegerInputComponent,
    CheckboxInputComponent,
  ],
  templateUrl: 'configuracao-form.component.html',
})
export class ConfiguracaoFormComponent
  extends BaseFormComponent
  implements OnInit
{
  configuracao: ConfiguracaoDto | undefined;

  constructor(
    private formBuilder: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private configuracaoService: ConfiguracaoService,
    private toastService: ToastService
  ) {
    super();

    this.route.data.subscribe((routeData) => {
      this.configuracao = routeData['preload']['configuracao'];
    });
  }

  ngOnInit(): void {
    this.buildForm();
  }

  private buildForm() {
    this.form = this.formBuilder.group({
      smtpServidor: [
        this.configuracao?.smtpServidor,
        [Validators.required, Validators.maxLength(150)],
      ],
      smtpPorta: [
        this.configuracao?.smtpPorta,
        [Validators.required, Validators.min(1), Validators.max(65535)],
      ],
      smtpUsuario: [
        this.configuracao?.smtpUsuario,
        [Validators.required, Validators.maxLength(150)],
      ],
      smtpSenha: [
        this.configuracao?.smtpSenha,
        [Validators.required, Validators.maxLength(50)],
      ],
      smtpSsl: [this.configuracao?.smtpSsl ?? true, [Validators.required]],
      fromNome: [
        this.configuracao?.fromNome,
        [Validators.required, Validators.maxLength(150)],
      ],
      fromEmail: [
        this.configuracao?.fromEmail,
        [
          Validators.required,
          Validators.maxLength(150),
          CustomValidatorsHelper.email,
        ],
      ],
      //logo: [this.configuracao?.logo, []],
      nomeEmpresa: [
        this.configuracao?.nomeEmpresa,
        [Validators.required, Validators.maxLength(150)],
      ],
      razaoSocial: [
        this.configuracao?.razaoSocial,
        [Validators.required, Validators.maxLength(150)],
      ],
      cnpj: [
        this.configuracao?.cnpj,
        [Validators.required, CustomValidatorsHelper.cnpj],
      ],
      endereco: [
        this.configuracao?.endereco,
        [Validators.required, Validators.maxLength(150)],
      ],
      telefone: [
        this.configuracao?.telefone,
        [Validators.required, Validators.maxLength(20)],
      ],
      email: [
        this.configuracao?.email,
        [
          Validators.required,
          Validators.maxLength(150),
          CustomValidatorsHelper.email,
        ],
      ],
      site: [
        this.configuracao?.site,
        [Validators.required, Validators.maxLength(150)],
      ],
      whatsapp: [
        this.configuracao?.whatsapp,
        [Validators.required, Validators.maxLength(20)],
      ],
    });
  }

  override submit(): void {
    const viewModel: UpdateConfiguracaoViewModel = Object.assign(
      {},
      this.form!.getRawValue()
    );

    this.configuracaoService.update(viewModel).subscribe(() => {
      this.toastService.Success('Configurações atualizada com sucesso!');

      this.router.navigate(['configuracoes']);
    });
  }
}
