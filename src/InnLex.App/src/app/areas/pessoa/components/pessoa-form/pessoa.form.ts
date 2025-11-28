import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { FormActionEnum } from '../../../../../core/enums/form-action.enum';
import { CredencialDto, EmailDto, EnderecoDto, NotaDto, PessoaDto, SiteDto, TelefoneDto } from '../../models/pessoa-dtos';

export interface PessoaForm {
  id: FormControl<string | null>;
  tipoPessoa: FormControl<number | null>;
  razaoSocial: FormControl<string | null>;
  nomeFantasia: FormControl<string | null>;
  perfil: FormControl<number | null>;
  telefones: FormArray<FormGroup<PessoaFormTelefone>>;
  emails: FormArray<FormGroup<PessoaFormEmail>>;
  sites: FormArray<FormGroup<PessoaFormSite>>;
  enderecos: FormArray<FormGroup<PessoaFormEndereco>>;
  complemento: FormGroup<PessoaFormComplemento>;
  documentacao: FormGroup<PessoaFormDocumentacao>;
  credenciais: FormArray<FormGroup<PesssoaFormCredencial>>;
  notas: FormArray<FormGroup<PesssoaFormNota>>;
}

export interface PessoaFormTelefone {
  tipoTelefone: FormControl<number | null>;
  numero: FormControl<string | null>;
  operadora: FormControl<string | null>;
}

export interface PessoaFormEmail {
  tipoEmail: FormControl<number | null>;
  valor: FormControl<string | null>;
}

export interface PessoaFormSite {
  valor: FormControl<string | null>;
}

export interface PessoaFormEndereco {
  tipoEndereco: FormControl<number | null>;
  cep: FormControl<string | null>;
  logradouro: FormControl<string | null>;
  numero: FormControl<string | null>;
  complemento: FormControl<string | null>;
  bairro: FormControl<string | null>;
  cidade: FormControl<string | null>;
  uf: FormControl<string | null>;
}

export interface PessoaFormComplemento {
  nascimento: FormControl<Date | null>;
  empresa: FormControl<string | null>;
  profissao: FormControl<string | null>;
  atividadeEconomica: FormControl<string | null>;
  estadoCivil: FormControl<string | null>;
  tratamento: FormControl<number | null>;
  codigo: FormControl<string | null>;
  nomePai: FormControl<string | null>;
  nomeMae: FormControl<string | null>;
  naturalidade: FormControl<string | null>;
  nacionalidade: FormControl<string | null>;
  comentarios: FormControl<string | null>;
  contaBancaria: FormGroup<PessoaFormContabancaria>;
}

export interface PessoaFormContabancaria {
  tipoContaBancaria: FormControl<number | null>;
  banco: FormControl<string | null>;
  agencia: FormControl<string | null>;
  conta: FormControl<string | null>;
  pix: FormControl<string | null>;
}

export interface PessoaFormDocumentacao {
  inscricaoFederal: FormControl<string | null>;
  inscricaoEstadual: FormControl<string | null>;
  inscricaoMunicipal: FormControl<string | null>;
  optanteSimples: FormControl<boolean | null>;
  rg: FormControl<string | null>;
  ctps: FormControl<string | null>;
  pis: FormControl<string | null>;
  tituloEleitor: FormControl<string | null>;
  cnh: FormControl<string | null>;
  passaporte: FormControl<string | null>;
  certidaoReservista: FormControl<string | null>;
}

export interface PesssoaFormCredencial {
  descricao: FormControl<string | null>;
  usuario: FormControl<string | null>;
  senha: FormControl<string | null>;
  comentarios: FormControl<string | null>;
}

export interface PesssoaFormNota {
  id: FormControl<string | null>;
  titulo: FormControl<string | null>;
  descricao: FormControl<string | null>;
}

export class PessoaFormBuilder {
  public static buildForm(
    action: FormActionEnum,
    pessoa: PessoaDto | undefined
  ): FormGroup<PessoaForm> {
    const form = new FormGroup<PessoaForm>({
      id: new FormControl(
        pessoa?.id ?? null,
        action == FormActionEnum.Edit ? [Validators.required] : []
      ),
      tipoPessoa: new FormControl(pessoa?.tipoPessoa ?? 0, [
        Validators.required,
      ]),
      razaoSocial: new FormControl(pessoa?.razaoSocial ?? "", [
        Validators.required,
        Validators.maxLength(100),
      ]),
      nomeFantasia: new FormControl(pessoa?.nomeFantasia ?? "", [
        Validators.maxLength(100),
      ]),
      perfil: new FormControl(pessoa?.perfil ?? 1),
      telefones: new FormArray<FormGroup<PessoaFormTelefone>>([]),
      emails: new FormArray<FormGroup<PessoaFormEmail>>([]),
      sites: new FormArray<FormGroup<PessoaFormSite>>([]),
      enderecos: new FormArray<FormGroup<PessoaFormEndereco>>([]),
      complemento: new FormGroup<PessoaFormComplemento>({
        nascimento: new FormControl(pessoa?.complemento?.nascimento != null ? new Date(pessoa?.complemento?.nascimento) : null),
        empresa: new FormControl(pessoa?.complemento?.empresa ?? "", [
          Validators.maxLength(100),
        ]),
        profissao: new FormControl(pessoa?.complemento?.profissao ?? "", [
          Validators.maxLength(100),
        ]),
        atividadeEconomica: new FormControl(
          pessoa?.complemento?.atividadeEconomica ?? "",
          [Validators.maxLength(20)]
        ),
        estadoCivil: new FormControl(pessoa?.complemento?.estadoCivil ?? "", [
          Validators.maxLength(20),
        ]),
        tratamento: new FormControl(pessoa?.complemento?.tratamento ?? null),
        codigo: new FormControl(pessoa?.complemento?.codigo ?? "", [
          Validators.maxLength(20),
        ]),
        nomePai: new FormControl(pessoa?.complemento?.nomePai ?? "", [
          Validators.maxLength(100),
        ]),
        nomeMae: new FormControl(pessoa?.complemento?.nomeMae ?? "", [
          Validators.maxLength(100),
        ]),
        naturalidade: new FormControl(pessoa?.complemento?.naturalidade ?? "", [
          Validators.maxLength(100),
        ]),
        nacionalidade: new FormControl(pessoa?.complemento?.nacionalidade ?? "", [
          Validators.maxLength(100),
        ]),
        comentarios: new FormControl(pessoa?.complemento?.comentarios ?? ""),
        contaBancaria: new FormGroup<PessoaFormContabancaria>({
          tipoContaBancaria: new FormControl(
            pessoa?.complemento?.contaBancaria?.tipoContaBancaria ?? null
          ),
          banco: new FormControl(pessoa?.complemento?.contaBancaria?.banco ?? "", [
            Validators.maxLength(20),
          ]),
          agencia: new FormControl(
            pessoa?.complemento?.contaBancaria?.agencia ?? "",
            [Validators.maxLength(10)]
          ),
          conta: new FormControl(pessoa?.complemento?.contaBancaria?.conta ?? "", [
            Validators.maxLength(20),
          ]),
          pix: new FormControl(pessoa?.complemento?.contaBancaria?.pix ?? "", [
            Validators.maxLength(20),
          ]),
        }),
      }),
      documentacao: new FormGroup<PessoaFormDocumentacao>({
        inscricaoFederal: new FormControl(
          pessoa?.documentacao?.inscricaoFederal ?? "",
          [Validators.maxLength(14)]
        ),
        inscricaoEstadual: new FormControl(
          pessoa?.documentacao?.inscricaoEstadual ?? "",
          [Validators.maxLength(20)]
        ),
        inscricaoMunicipal: new FormControl(
          pessoa?.documentacao?.inscricaoMunicipal ?? "",
          [Validators.maxLength(20)]
        ),
        optanteSimples: new FormControl(pessoa?.documentacao?.optanteSimples ?? false),
        rg: new FormControl(pessoa?.documentacao?.rg ?? "", [
          Validators.maxLength(20),
        ]),
        ctps: new FormControl(pessoa?.documentacao?.ctps ?? "", [
          Validators.maxLength(40),
        ]),
        pis: new FormControl(pessoa?.documentacao?.pis ?? "", [
          Validators.maxLength(20),
        ]),
        tituloEleitor: new FormControl(pessoa?.documentacao?.tituloEleitor ?? "", [
          Validators.maxLength(20),
        ]),
        cnh: new FormControl(pessoa?.documentacao?.cnh ?? "", [
          Validators.maxLength(20),
        ]),
        passaporte: new FormControl(pessoa?.documentacao?.passaporte ?? "", [
          Validators.maxLength(20),
        ]),
        certidaoReservista: new FormControl(
          pessoa?.documentacao?.certidaoReservista ?? "",
          [Validators.maxLength(20)]
        ),
      }),
      credenciais: new FormArray<FormGroup<PesssoaFormCredencial>>([]),
      notas: new FormArray<FormGroup<PesssoaFormNota>>([]),
    });

    if (pessoa != null && pessoa.telefones?.length > 0)
      pessoa.telefones?.forEach((telefone) => this.addTelefone(form, telefone));
    else this.addTelefone(form, null);

    if (pessoa != null && pessoa.emails?.length > 0)
      pessoa.emails?.forEach((email) => this.addEmail(form, email));
    else this.addEmail(form, null);

    if (pessoa != null && pessoa.sites?.length > 0)
      pessoa.sites?.forEach((site) => this.addSite(form, site));
    else this.addSite(form, null);

    if (pessoa != null && pessoa.enderecos?.length > 0)
      pessoa.enderecos?.forEach((endereco) => this.addEndereco(form, endereco));
    else this.addEndereco(form, null);

    if (pessoa != null && pessoa.credenciais?.length > 0)
      pessoa.credenciais?.forEach((credencial) =>
        this.addCredencial(form, credencial)
      );
    else this.addCredencial(form, null);

    return form;
  }

  public static addTelefone(
    form: FormGroup<PessoaForm>,
    model: TelefoneDto | null
  ) {
    return form.controls.telefones.push(
      new FormGroup<PessoaFormTelefone>({
        tipoTelefone: new FormControl(model?.tipoTelefone ?? null),
        numero: new FormControl(model?.numero ?? null, [
          Validators.maxLength(11),
        ]),
        operadora: new FormControl(model?.operadora ?? null, [
          Validators.maxLength(20),
        ]),
      })
    );
  }

  public static removeTelefone(form: FormGroup<PessoaForm>, indice: number) {
    form.controls.telefones.removeAt(indice);
  }

  public static addEmail(form: FormGroup<PessoaForm>, model: EmailDto | null) {
    form.controls.emails.push(
      new FormGroup<PessoaFormEmail>({
        tipoEmail: new FormControl(model?.tipoEmail ?? null),
        valor: new FormControl(model?.valor ?? null, [
          Validators.maxLength(150),
        ]),
      })
    );
  }

  public static removeEmail(form: FormGroup<PessoaForm>, indice: number) {
    form.controls.emails.removeAt(indice);
  }

  public static addSite(form: FormGroup<PessoaForm>, model: SiteDto | null) {
    form.controls.sites.push(
      new FormGroup<PessoaFormSite>({
        valor: new FormControl(model?.valor ?? null, [
          Validators.maxLength(150),
        ]),
      })
    );
  }

  public static removeSite(form: FormGroup<PessoaForm>, indice: number) {
    form.controls.sites.removeAt(indice);
  }

  public static addEndereco = (
    form: FormGroup<PessoaForm>,
    model: EnderecoDto | null
  ) =>
    form.controls.enderecos.push(
      new FormGroup<PessoaFormEndereco>({
        tipoEndereco: new FormControl(model?.tipoEndereco ?? null),
        cep: new FormControl(model?.cep ?? null, [Validators.maxLength(8)]),
        logradouro: new FormControl(model?.logradouro ?? null, [
          Validators.maxLength(150),
        ]),
        numero: new FormControl(model?.numero ?? null, [
          Validators.maxLength(10),
        ]),
        complemento: new FormControl(model?.complemento ?? null, [
          Validators.maxLength(20),
        ]),
        bairro: new FormControl(model?.bairro ?? null, [
          Validators.maxLength(100),
        ]),
        cidade: new FormControl(model?.cidade ?? null, [
          Validators.maxLength(100),
        ]),
        uf: new FormControl(model?.uf ?? null, [Validators.maxLength(2)]),
      })
    );

  public static removeEndereco(form: FormGroup<PessoaForm>, indice: number) {
    form.controls.enderecos.removeAt(indice);
  }

  public static addCredencial = (
    form: FormGroup<PessoaForm>,
    model: CredencialDto | null
  ) =>
    form.controls.credenciais.push(
      new FormGroup<PesssoaFormCredencial>({
        descricao: new FormControl(model?.descricao ?? null, [
          Validators.maxLength(30),
        ]),
        usuario: new FormControl(model?.usuario ?? null, [
          Validators.maxLength(150),
        ]),
        senha: new FormControl(model?.senha ?? null, [
          Validators.maxLength(50),
        ]),
        comentarios: new FormControl(model?.comentarios ?? null, [
          Validators.maxLength(250),
        ]),
      })
    );

  public static removeCredencial(form: FormGroup<PessoaForm>, indice: number) {
    form.controls.credenciais.removeAt(indice);
  }

  public static addNota = (
    form: FormGroup<PessoaForm>,
    model: NotaDto | null
  ) =>
    form.controls.notas.push(
      new FormGroup<PesssoaFormNota>({
        id: new FormControl(model?.id ?? null, []),
        titulo: new FormControl(model?.titulo ?? null, [
          Validators.maxLength(50),
        ]),
        descricao: new FormControl(model?.descricao ?? null, []),
      })
    );

  public static removeNota(form: FormGroup<PessoaForm>, indice: number) {
    form.controls.notas.removeAt(indice);
  }
}
