import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import cepPromise from 'cep-promise';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { RadioButtonModule } from 'primeng/radiobutton';
import { TabViewModule } from 'primeng/tabview';
import { forkJoin, of } from 'rxjs';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { EnumService } from '../../../../../core/services/enum.service';
import { ToastService } from '../../../../../core/services/toast.service';
import { BaseFormComponent } from '../../../../../shared/components/base-form/base-form.component';
import { DateInputComponent } from '../../../../../shared/components/inputs/date-input/date-input.component';
import { DropdownInputComponent } from '../../../../../shared/components/inputs/dropdown-input/dropdown-input.component';
import { MaskedTextInputComponent } from '../../../../../shared/components/inputs/masked-text-input/masked-text-input.component';
import { PasswordInputComponent } from '../../../../../shared/components/inputs/password-input/password-input.component';
import { TextInputComponent } from '../../../../../shared/components/inputs/text-input/text-input.component';
import { TextareaInputComponent } from '../../../../../shared/components/inputs/textarea-input/textarea-input.component';
import { NotaDto, PessoaDto } from '../../models/pessoa-dtos';
import {
  AddPessoaViewModel,
  UpdatePessoaViewModel,
} from '../../models/pessoa-viewmodels';
import { PessoaService } from '../../services/pessoa.service';
import { PessoaForm, PessoaFormBuilder } from './pessoa.form';

@Component({
  selector: 'app-pessoas-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    RadioButtonModule,
    TabViewModule,
    DropdownInputComponent,
    TextInputComponent,
    MaskedTextInputComponent,
    TextareaInputComponent,
    PasswordInputComponent,
    DateInputComponent,
  ],
  templateUrl: 'pessoa-form.component.html',
})
export class PessoaFormComponent extends BaseFormComponent implements OnInit {
  @Input() modal: boolean = false;
  @Input() data: any = {};
  @Output() pessoaCadastrada = new EventEmitter<PessoaDto | null>();

  override form: FormGroup<PessoaForm> | undefined;
  actionName: string = '';

  pessoaId: string | null = null;

  action: FormActionEnum | undefined;
  pessoa: PessoaDto | undefined;
  notas: NotaDto[] = [];
  tipoPerfil: SelectItem[] = [];
  tipoTelefone: SelectItem[] = [];
  tipoEmail: SelectItem[] = [];
  tipoEndereco: SelectItem[] = [];
  uf: SelectItem[] = [];
  tratamento: SelectItem[] = [];
  tipoContaBancaria: SelectItem[] = [];
  simNao: SelectItem[] = [
    { label: 'Sim', value: true },
    { label: 'Não', value: false },
  ];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private pessoaService: PessoaService,
    private enumService: EnumService,
    private toastService: ToastService
  ) {
    super();

    this.action = this.route.snapshot.data['action'] as FormActionEnum;

    this.form = PessoaFormBuilder.buildForm(
      this.action as FormActionEnum,
      this.pessoa
    );

    this.pessoaId = this.route.snapshot.params['id'];
  }

  ngOnInit(): void {
    if (this.modal) {
      this.pessoaId = this.data.id;
      this.action = this.data.action as FormActionEnum;
    }

    this.carregaDados(this.pessoaId);
  }

  private carregaDados(id: string | null) {
    forkJoin([
      this.route.snapshot.data['action'] == FormActionEnum.Edit
        ? id != null
          ? this.pessoaService.get(id)
          : of(undefined)
        : of(undefined),
      this.route.snapshot.data['action'] == FormActionEnum.Edit
        ? id != null
          ? this.pessoaService.getNotas(id)
          : of([])
        : of([]),
      this.enumService.tipoPerfil(),
      this.enumService.tipoTelefone(),
      this.enumService.tipoEmail(),
      this.enumService.tipoEndereco(),
      this.enumService.uf(),
      this.enumService.tratamento(),
      this.enumService.tipoContaBancaria(),
    ]).subscribe((responsens) => {
      this.pessoa = responsens[0];
      this.notas = responsens[1];
      this.tipoPerfil = responsens[2];
      this.tipoTelefone = responsens[3];
      this.tipoEmail = responsens[4];
      this.tipoEndereco = responsens[5];
      this.uf = responsens[6];
      this.tratamento = responsens[7];
      this.tipoContaBancaria = responsens[8];

      this.InicializaForm();
    });
  }

  InicializaForm(): void {
    this.form = PessoaFormBuilder.buildForm(
      this.action as FormActionEnum,
      this.pessoa
    );

    if (this.notas.length == 0) PessoaFormBuilder.addNota(this.form!, null);
    else this.notas.forEach((x) => PessoaFormBuilder.addNota(this.form!, x));

    if (this.modal) {
      this.form!.controls.perfil.setValue(2);
      this.form!.controls.razaoSocial.setValue(this.data.nome ?? '');
    }
  }

  addTelefone = PessoaFormBuilder.addTelefone;
  addEmail = PessoaFormBuilder.addEmail;
  addSite = PessoaFormBuilder.addSite;
  addEndereco = PessoaFormBuilder.addEndereco;
  addCredencial = PessoaFormBuilder.addCredencial;
  addNota = PessoaFormBuilder.addNota;

  buscaCep(cep: any, indice: number) {
    cep = cep?.replace('.', '').replace('_', '').replace('-', '') ?? '';

    if (cep.length != 8) return;

    cepPromise(cep).then(
      (data) => {
        const endereco =
          this.form!.controls.enderecos.controls[indice].controls;

        endereco.logradouro.setValue(data.street);
        endereco.bairro.setValue(data.neighborhood);
        endereco.cidade.setValue(data.city);
        endereco.uf.setValue(data.state);
      },
      () => {}
    );
  }

  validateAndSubmit() {
    this.onSubmit();

    if (!this.form!.valid)
      this.toastService.Warning('Verifique os campos obrigatórios!');
  }

  lista = () => this.router.navigate(['contatos']);

  override submit(): void {
    if (this.action == FormActionEnum.Create) {
      let viewModel: AddPessoaViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.pessoaService.create(viewModel).subscribe((id) => {
        this.toastService.Success('Registro incluído com sucesso!');

        if (!this.modal) this.router.navigate([`contatos/visualizar/${id}`]);
        else
          this.pessoaService
            .get(id!)
            .subscribe((data) => this.pessoaCadastrada.emit(data));
      });
    } else {
      const viewModel: UpdatePessoaViewModel = Object.assign(
        {},
        this.form!.getRawValue() as any
      );

      this.pessoaService.update(viewModel).subscribe((id) => {
        this.toastService.Success('Registro atualizado com sucesso!');

        if (!this.modal) this.router.navigate([`contatos/visualizar/${id}`]);
        else
          this.pessoaService
            .get(id!)
            .subscribe((data) => this.pessoaCadastrada.emit(data));
      });
    }
  }
}
