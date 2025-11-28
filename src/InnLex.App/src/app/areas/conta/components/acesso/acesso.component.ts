import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { CustomValidatorsHelper } from '../../../../../core/helpers/custom-validators.helper';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { LoginUserViewModel } from '../../models/login-user.viewmodel';
import { ContaService } from '../../services/conta.service';

@Component({
  selector: 'app-acesso',
  standalone: true,
  templateUrl: 'acesso.component.html',
  styleUrl : 'acesso.component.scss',
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    InputTextModule,
    ButtonModule,
    PasswordModule,
  ],
})
export class AcessoComponent extends BaseFormComponent implements OnInit {
  redirectUrl: string | null = null;

  constructor(
    private formBuilder: FormBuilder,
    private activatedRoute: ActivatedRoute,
    private router: Router,
    private contaService: ContaService
  ) {
    super();

    this.activatedRoute.queryParams.subscribe(
      (params) => (this.redirectUrl = params['return'])
    );
  }

  ngOnInit(): void {
    this.form = this.formBuilder.group({
      email: ['', [Validators.required, CustomValidatorsHelper.email]],
      senha: [null, [Validators.required]],
    });
  }

  override submit(): void {
    const data: LoginUserViewModel = Object.assign({}, this.form!.getRawValue());

    this.contaService.login(data).subscribe((data) => {
      if (this.redirectUrl !== undefined && this.redirectUrl != null)
        this.router.navigate([this.redirectUrl]);
      else this.router.navigate(['/']);
    });
  }
}
