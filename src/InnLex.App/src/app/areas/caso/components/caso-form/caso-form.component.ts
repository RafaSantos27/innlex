import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { TipoAcessoEnum } from '../../../../../core/enums/tipo-acesso.enum';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { DateInputComponent } from '../../../../../shared/components/inputs/date-input/date-input.component';
import { DropdownInputComponent } from '../../../../../shared/components/inputs/dropdown-input/dropdown-input.component';
import { IntegerInputComponent } from '../../../../../shared/components/inputs/integer-input/integer-input.component';
import { MoedaInputComponent } from '../../../../../shared/components/inputs/moeda-input/moeda-input.component';
import { RadioInputComponent } from '../../../../../shared/components/inputs/radio-input/radio-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { SharedDataService } from '../../../../../shared/services/shared-data.service';
import { PessoaInputComponent } from '../../../pessoa/inputs/pessoa-input/pessoa-input.component';
import { AcaoInputComponent } from '../../inputs/acao-input/acao-input.component';
import { ForoInputComponent } from '../../inputs/foro-input/foro-input.component';
import { PastaInputComponent } from '../../inputs/pasta-input/pasta-input.component';
import { QualificacaoInputComponent } from '../../inputs/qualificacao-input/qualificacao-input.component';
import { VaraInputComponent } from '../../inputs/vara-input/vara-input.component';
import { CasoClienteDto, CasoDto } from '../../models/caso-dtos';
import { AddCasoViewModel, UpdateCasoViewModel } from '../../models/caso-viewmodels';
import { CasoService } from '../../services/caso.service';
import { CasoFormEnum } from './caso-form.enum';
import { CasoForm, CasoFormBuilder } from './caso.form';

@Component({
  selector: 'app-caso-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,

    PastaInputComponent,
    TextInputComponent,
    DropdownInputComponent,
    IntegerInputComponent,
    VaraInputComponent,
    AcaoInputComponent,
    ForoInputComponent,
    TextareaInputComponent,
    MoedaInputComponent,
    DateInputComponent,
    DropdownInputComponent,
    RadioInputComponent,
    PessoaInputComponent,
    QualificacaoInputComponent,
  ],
  templateUrl: 'caso-form.component.html',
})
export class CasoFormComponent extends BaseFormComponent implements OnInit {
  override form: FormGroup<CasoForm> | undefined;
  actionName: string = '';
  typeName: string = '';
  processo: boolean = false;

  action: FormActionEnum | undefined;
  type: CasoFormEnum | undefined;
  caso: CasoDto | undefined;
  responsaveis: AutocompleteDto[] = [];
  instancias: SelectItem[] = [];

  casoEnum = CasoFormEnum;
  tipoAcessoEnum = TipoAcessoEnum;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private casoService: CasoService,
    private toastService: ToastService,
    private sharedData: SharedDataService
  ) {
    super();

    this.route.data.subscribe((routeData) => {
      this.action = routeData['action'] as FormActionEnum;
      this.type = routeData['type'] as CasoFormEnum;
      this.caso = routeData['preload']['caso'] as CasoDto;
      this.responsaveis = routeData['preload'][
        'responsaveis'
      ] as AutocompleteDto[];
      this.instancias = routeData['preload']['instancias'] as SelectItem[];

      this.form = CasoFormBuilder.buildForm(this.action, this.caso, this.type);
      this.actionName =
        this.action == FormActionEnum.Create ? 'Incluir' : 'Alterar';
      this.typeName = this.type == CasoFormEnum.Caso ? 'Caso' : 'Processo';
      this.processo = this.type == CasoFormEnum.Processo;
    });
  }

  ngOnInit(): void {
    const cliente = this.sharedData.getUsuarioCaso();

    if (cliente) {
      CasoFormBuilder.removeCliente(this.form!, 0);
      CasoFormBuilder.addCliente(this.form!, {
        pessoa: { id: cliente.id, razaoSocial: cliente.nome },
        qualificacao: null,
      } as Partial<CasoClienteDto>);
    }
  }

  addCliente = CasoFormBuilder.addCliente;
  addEnvolvido = CasoFormBuilder.addEnvolvido;

  validateAndSubmit() {
    this.form?.controls.clientes.controls.forEach((cliente) => {
      if ((cliente.controls.pessoa.value?.nome?.trim() ?? '') == '') {
        cliente.controls.pessoa.setErrors({ required: true });
        cliente.controls.pessoa.markAsTouched();
      }

      if (
        this.type == CasoFormEnum.Processo &&
        (cliente.controls.qualificacao.value?.nome?.trim() ?? '') == ''
      ) {
        cliente.controls.qualificacao.setErrors({ required: true });
        cliente.controls.qualificacao.markAsTouched();
      }
    });

    this.onSubmit();

    if (!this.form!.valid)
      this.toastService.Warning('Verifique os campos obrigatórios!');
  }

  lista = () => this.router.navigate(['casos-processos']);

  override submit(): void {
    var rota = this.type == CasoFormEnum.Processo ? 'processo' : 'caso';

    if (this.action == FormActionEnum.Create) {
      let viewModel: AddCasoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.casoService.create(viewModel).subscribe((id) => {
        this.toastService.Success('Registro incluído com sucesso!');
        this.router.navigate([`casos-processos/visualizar/${rota}/${id}`]);
      });
    } else {
      const viewModel: UpdateCasoViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.casoService.update(viewModel).subscribe((id) => {
        this.toastService.Success('Registro atualizado com sucesso!');
        this.router.navigate([`casos-processos/visualizar/${rota}/${id}`]);
      });
    }
  }
}
