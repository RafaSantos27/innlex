import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { CheckboxInputComponent } from '../../../../../shared/components/inputs/checkbox-input/checkbox-input.component';
import { DropdownInputComponent } from '../../../../../shared/components/inputs/dropdown-input/dropdown-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { SharedDataService } from '../../../../../shared/services/shared-data.service';
import { ProcessoCasoInputComponent } from '../../../caso/inputs/processo-caso-input/processo-caso-input.component';
import { PessoaInputComponent } from '../../../pessoa/inputs/pessoa-input/pessoa-input.component';

import { AtendimentoService } from '../../services/atendimento.service';
import { AtendimentoForm, AtendimentoFormBuilder } from './atendimento-form';
import { AtendimentoDto, AnotacaoDto } from '../../models/atendimento-dtos';
import {
  AddAtendimentoClienteViewModel,
  AddAtendimentoCasoViewModel,
  AddAtendimentoViewModel,
  UpdateAtendimentoViewModel,
} from '../../models/atendimento-viewmodels';

@Component({
  selector: 'app-atendimento-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    TextInputComponent,
    TextareaInputComponent,
    ProcessoCasoInputComponent,
    PessoaInputComponent,
    DropdownInputComponent,
    CheckboxInputComponent,
  ],
  templateUrl: 'atendimento-form.component.html',
})
export class AtendimentoFormComponent
  extends BaseFormComponent
  implements OnInit
{
  override form: FormGroup<AtendimentoForm> | undefined;
  actionName: string = '';

  action: FormActionEnum | undefined;
  atendimento: AtendimentoDto | undefined;
  anotacacao: AtendimentoDto | undefined;
  primeiraAnotacao: AnotacaoDto | undefined;
  prioridades: SelectItem[] = [];
  formBuilder: AtendimentoFormBuilder = {};

  clientesFiltrados: AddAtendimentoClienteViewModel[] = [];
  casosFiltrados: AddAtendimentoCasoViewModel[] = [];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private atendimentoService: AtendimentoService,
    private toastService: ToastService,
    private sharedData: SharedDataService
  ) {
    super();

    this.route.data.subscribe((routeData) => {
      this.action = routeData['action'] as FormActionEnum;
      this.atendimento = routeData['preload']['atendimento'] as AtendimentoDto;
      this.primeiraAnotacao = routeData['preload'][
        'primeiraAnotacao'
      ] as AnotacaoDto;
      this.prioridades = routeData['preload']['prioridades'] as SelectItem[];

      this.form = AtendimentoFormBuilder.buildForm(
        this.action,
        this.atendimento,
        this.primeiraAnotacao
      );

      this.actionName =
        this.action == FormActionEnum.Create ? 'Incluir' : 'Alterar';
    });
  }

  ngOnInit(): void {
    const cliente = this.sharedData.getUsuarioAtendimento();

    if (cliente) {
      this.removeCliente(0);
      this.addCliente(this.form!, {
        id: cliente.id!,
        razaoSocial: cliente.nome!,
      });
    }
  }

  addCliente = AtendimentoFormBuilder.addCliente;

  removeCliente = (indice: number) =>
    this.form?.controls.clientes.removeAt(indice);

  validateAndSubmit() {
    this.onSubmit();

    if (!this.form!.valid)
      this.toastService.Warning('Verifique os campos obrigatórios!');
  }

  lista = () => this.router.navigate(['atendimentos']);

  override submit(): void {
    if (this.action == FormActionEnum.Create) {
      let viewModel: AddAtendimentoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.atendimentoService.create(viewModel).subscribe((id) => {
        this.toastService.Success('Registro incluído com sucesso!');
        this.router.navigate([`atendimentos/visualizar/${id}`]);
      });
    } else {
      const viewModel: UpdateAtendimentoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.atendimentoService.update(viewModel).subscribe((id) => {
        this.toastService.Success('Registro atualizado com sucesso!');
        this.router.navigate([`atendimentos/visualizar/${id}`]);
      });
    }
  }
}
